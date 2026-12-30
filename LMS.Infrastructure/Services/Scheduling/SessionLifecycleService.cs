using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Options;
using LMS.Application.Common.Services;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace LMS.Infrastructure.Services.Scheduling
{
    public class SessionLifecycleService : ISessionLifecycleService
    {
        private const int BatchSize = 500;
        private const int AttendanceBackfillDays = 7;

        private readonly ILmsDbContext _context;
        private readonly SchedulingOptions _options;
        private readonly IInstructorBanJobScheduler _banJobScheduler;

        public SessionLifecycleService(
            ILmsDbContext context,
            IOptions<SchedulingOptions> options,
            IInstructorBanJobScheduler banJobScheduler)
        {
            _context = context;
            _options = options.Value;
            _banJobScheduler = banJobScheduler;
        }

        public async Task<int> ExpireElapsedSessionsAsync(CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            var confirmedCutoff = now;

            var elapsed = await _context.Sessions
                .Where(session => session.Status == SessionStatus.Confirmed
                    && session.EndsAtUtc <= confirmedCutoff)
                .OrderBy(session => session.EndsAtUtc)
                .Take(BatchSize)
                .ToListAsync(cancellationToken);

            var backfilled = await _context.Sessions
                .Where(session => session.Status == SessionStatus.Completed
                    && session.EndsAtUtc >= now.AddDays(-AttendanceBackfillDays)
                    && !session.Attendances.Any()
                    && session.Bookings.Any(booking => booking.Status == BookingStatus.Confirmed))
                .OrderBy(session => session.EndsAtUtc)
                .Take(BatchSize)
                .ToListAsync(cancellationToken);

            if (elapsed.Count > 0)
            {
                CloseElapsedSessions(elapsed);
            }

            await RecordAttendanceAsync(elapsed, backfilled, now, cancellationToken);

            await CloseUnderfilledGroupSessionsAsync(now, cancellationToken);

            await CloseHostAbsentSessionsAsync(now, cancellationToken);

            await ReleaseSettledEarningsAsync(confirmedCutoff, cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);
            return elapsed.Count;
        }

        public async Task FinalizeSessionAsync(
            Guid sessionId,
            DateTime endedAtUtc,
            CancellationToken cancellationToken = default)
        {
            var session = await _context.Sessions
                .FirstOrDefaultAsync(item => item.Id == sessionId, cancellationToken);

            if (session is null || session.Status != SessionStatus.Confirmed)
            {
                return;
            }

            session.Complete();

            await RecordAttendanceAsync(
                new List<Session> { session },
                new List<Session>(),
                endedAtUtc,
                cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);
        }

        private static void CloseElapsedSessions(IEnumerable<Domain.Entities.Session> elapsed)
        {
            foreach (var session in elapsed)
            {
                session.Complete();
            }
        }

        private async Task RecordAttendanceAsync(
            List<Domain.Entities.Session> justClosed,
            List<Domain.Entities.Session> backfilled,
            DateTime nowUtc,
            CancellationToken cancellationToken)
        {
            var targets = justClosed
                .Concat(backfilled)
                .Where(session => session.Status == SessionStatus.Completed)
                .GroupBy(session => session.Id)
                .Select(group => group.First())
                .ToList();

            if (targets.Count == 0)
            {
                return;
            }

            var settleable = justClosed
                .Where(session => session.Status == SessionStatus.Completed)
                .Select(session => session.Id)
                .ToHashSet();

            var sessionIds = targets.Select(session => session.Id).ToList();

            var seats = await _context.SessionBookings
                .Where(booking => sessionIds.Contains(booking.SessionId)
                    && booking.Status == BookingStatus.Confirmed)
                .Select(booking => new Seat(
                    booking.SessionId,
                    booking.LearnerId,
                    booking.IsPaid,
                    booking.Learner.UserId))
                .ToListAsync(cancellationToken);

            var recorded = (await _context.SessionAttendances
                    .Where(attendance => sessionIds.Contains(attendance.SessionId))
                    .Select(attendance => new AttendedKey(attendance.SessionId, attendance.LearnerId))
                    .ToListAsync(cancellationToken))
                .ToHashSet();

            var joined = await _context.LiveRooms
                .Where(room => sessionIds.Contains(room.SessionId))
                .SelectMany(room => room.Participants, (room, participant) => new Join(
                    room.SessionId,
                    participant.UserId,
                    participant.Role,
                    participant.JoinedAtUtc,
                    participant.LeftAtUtc))
                .ToListAsync(cancellationToken);

            var seatsBySession = seats.GroupBy(seat => seat.SessionId)
                .ToDictionary(group => group.Key, group => group.ToList());

            var joinsBySession = joined.GroupBy(row => row.SessionId)
                .ToDictionary(group => group.Key, group => group.ToList());

            var refunds = new List<(Domain.Entities.Session Session, List<Seat> Seats)>();

            foreach (var session in targets)
            {
                if (!seatsBySession.TryGetValue(session.Id, out var sessionSeats))
                {
                    continue;
                }

                joinsBySession.TryGetValue(session.Id, out var sessionJoins);
                sessionJoins ??= new List<Join>();

                var firstHostJoinedAtUtc = sessionJoins
                    .Where(row => row.Role == ParticipantRole.Host)
                    .Select(row => (DateTime?)row.JoinedAtUtc)
                    .Min();
                var hostOnTime = firstHostJoinedAtUtc is not null
                    && firstHostJoinedAtUtc <= session.StartsAtUtc.AddMinutes(_options.HostNoShowGraceMinutes);
                var lateAfter = session.StartsAtUtc.AddMinutes(_options.AttendanceLateGraceMinutes);

                foreach (var seat in sessionSeats)
                {
                    if (recorded.Contains(new AttendedKey(session.Id, seat.LearnerId)))
                    {
                        continue;
                    }

                    var seatJoins = sessionJoins
                        .Where(row => row.UserId == seat.LearnerUserId)
                        .ToList();

                    if (seatJoins.Count == 0)
                    {
                        _context.SessionAttendances.Add(SessionAttendance.Create(session.Id, seat.LearnerId));
                        continue;
                    }

                    var joinedAtUtc = seatJoins.Min(row => row.JoinedAtUtc);
                    var leftAtUtc = seatJoins.Any(row => row.LeftAtUtc is null)
                        ? (DateTime?)null
                        : seatJoins.Max(row => row.LeftAtUtc!.Value);

                    var endedAtUtc = leftAtUtc ?? (session.EndsAtUtc < nowUtc ? session.EndsAtUtc : nowUtc);
                    var minutes = (int)Math.Round((endedAtUtc - joinedAtUtc).TotalMinutes);

                    _context.SessionAttendances.Add(SessionAttendance.Create(
                        session.Id,
                        seat.LearnerId,
                        joinedAtUtc > lateAfter ? AttendanceStatus.Late : AttendanceStatus.Present,
                        joinedAtUtc,
                        leftAtUtc,
                        minutes < 0 ? 0 : minutes));
                }

                if (!hostOnTime && settleable.Contains(session.Id))
                {
                    session.MarkNoShow();
                    await RecordNoShowIncidentAsync(session, cancellationToken);

                    if (sessionSeats.Any(seat => seat.IsPaid))
                    {
                        refunds.Add((session, sessionSeats.Where(seat => seat.IsPaid).ToList()));
                    }
                }
            }

            foreach (var (session, sessionSeats) in refunds)
            {
                await RefundHostAbsentSeatsAsync(session, sessionSeats, cancellationToken);
            }
        }

        private async Task RefundHostAbsentSeatsAsync(
            Domain.Entities.Session session,
            List<Seat> seats,
            CancellationToken cancellationToken)
        {
            var sessionsToRefund = session.Credits;
            var learnerIds = seats.Select(seat => seat.LearnerId).ToList();

            var packages = await _context.LearnerPackages
                .Where(package => learnerIds.Contains(package.LearnerId) && package.Type == session.Type)
                .ToListAsync(cancellationToken);

            foreach (var learnerId in learnerIds.Distinct())
            {
                packages
                    .Where(package => package.LearnerId == learnerId)
                    .OrderByDescending(package => package.CreatedAt)
                    .FirstOrDefault()
                    ?.RefundSessions(sessionsToRefund);
            }

            var wallet = await _context.TeacherWallets
                .Include(w => w.Transactions)
                .FirstOrDefaultAsync(w => w.InstructorId == session.InstructorId, cancellationToken);

            wallet?.ReverseSessionEarnings(session.Id);
        }

        private async Task CloseUnderfilledGroupSessionsAsync(
            DateTime nowUtc,
            CancellationToken cancellationToken)
        {
            var joinClosesAt = nowUtc.AddHours(_options.GroupJoinCutoffHours);

            var candidates = await _context.Sessions
                .Where(session => session.Type == SessionType.Group
                    && session.Status == SessionStatus.Confirmed
                    && session.StartsAtUtc > nowUtc
                    && session.StartsAtUtc <= joinClosesAt)
                .Take(BatchSize)
                .ToListAsync(cancellationToken);

            if (candidates.Count == 0)
            {
                return;
            }

            var candidateIds = candidates.Select(session => session.Id).ToList();

            var paidSeats = await _context.SessionBookings
                .Where(booking => candidateIds.Contains(booking.SessionId)
                    && booking.IsPaid
                    && booking.Status == BookingStatus.Confirmed)
                .Select(booking => new Seat(
                    booking.SessionId,
                    booking.LearnerId,
                    booking.IsPaid,
                    booking.Learner.UserId))
                .ToListAsync(cancellationToken);

            var heldBookings = await _context.SessionBookings
                .Where(booking => candidateIds.Contains(booking.SessionId)
                    && booking.Status == BookingStatus.Confirmed)
                .ToListAsync(cancellationToken);

            foreach (var session in candidates)
            {
                var seats = paidSeats
                    .Where(seat => seat.SessionId == session.Id)
                    .ToList();

                if (seats.Count >= _options.GroupSessionMinParticipants)
                {
                    continue;
                }

                var reason =
                    $"Group session cancelled automatically: {seats.Count} paid seat(s) by the join cutoff, " +
                    $"minimum is {_options.GroupSessionMinParticipants}.";

                foreach (var booking in heldBookings.Where(booking => booking.SessionId == session.Id))
                {
                    booking.Cancel(null, reason);
                    session.ReleaseSeat();
                }

                session.Cancel(null, reason);

                if (seats.Count > 0)
                {
                    await RefundHostAbsentSeatsAsync(session, seats, cancellationToken);
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
        }

        private async Task CloseHostAbsentSessionsAsync(
            DateTime nowUtc,
            CancellationToken cancellationToken)
        {
            var graceCutoff = nowUtc.AddMinutes(-_options.HostNoShowGraceMinutes);
            var lookbackFloor = nowUtc.AddDays(-AttendanceBackfillDays);

            var candidates = await _context.Sessions
                .Where(session => session.Status == SessionStatus.Confirmed
                    && session.StartsAtUtc <= graceCutoff
                    && session.StartsAtUtc >= lookbackFloor)
                .Take(BatchSize)
                .ToListAsync(cancellationToken);

            if (candidates.Count == 0)
            {
                return;
            }

            var candidateIds = candidates.Select(session => session.Id).ToList();

            var hostFirstJoins = await _context.LiveRooms
                .Where(room => candidateIds.Contains(room.SessionId))
                .SelectMany(room => room.Participants
                        .Where(participant => participant.Role == ParticipantRole.Host),
                    (room, participant) => new HostJoin(room.SessionId, participant.JoinedAtUtc))
                .ToListAsync(cancellationToken);

            var firstHostJoinBySession = hostFirstJoins
                .GroupBy(join => join.SessionId)
                .ToDictionary(group => group.Key, group => group.Min(join => join.JoinedAtUtc));

            var absentSessions = candidates
                .Where(session => session.Status == SessionStatus.Confirmed)
                .Where(session => !firstHostJoinBySession.TryGetValue(session.Id, out var joinedAtUtc)
                    || joinedAtUtc > session.StartsAtUtc.AddMinutes(_options.HostNoShowGraceMinutes))
                .ToList();

            if (absentSessions.Count == 0)
            {
                return;
            }

            var absentIds = absentSessions.Select(session => session.Id).ToList();

            var paidSeats = await _context.SessionBookings
                .Where(booking => absentIds.Contains(booking.SessionId)
                    && booking.IsPaid
                    && booking.Status == BookingStatus.Confirmed)
                .Select(booking => new Seat(
                    booking.SessionId,
                    booking.LearnerId,
                    booking.IsPaid,
                    booking.Learner.UserId))
                .ToListAsync(cancellationToken);

            foreach (var session in absentSessions)
            {
                session.MarkNoShow();
                await RecordNoShowIncidentAsync(session, cancellationToken);

                var seats = paidSeats
                    .Where(seat => seat.SessionId == session.Id)
                    .ToList();

                if (seats.Count > 0)
                {
                    await RefundHostAbsentSeatsAsync(session, seats, cancellationToken);
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
        }

        private async Task ReleaseSettledEarningsAsync(DateTime cutoffUtc, CancellationToken cancellationToken)
        {
            var autoConfirmCutoff = cutoffUtc.AddHours(-72);
            var lateCancelWindow = TimeSpan.FromHours(12);

            var heldEarnings = await _context.TeacherWalletTransactions
                .Include(t => t.Wallet)
                    .ThenInclude(w => w.Transactions)
                .Include(t => t.Session)
                .Where(t => t.Type == WalletTransactionType.SessionEarning
                         && t.Status == WalletTransactionStatus.Held
                         && t.SessionId != null
                         && t.Session!.Status != SessionStatus.NoShow
                         && (
                             (t.Session.Status == SessionStatus.Completed
                              && t.Session.ConfirmationStatus == SessionConfirmationStatus.Pending
                              && t.Session.EndsAtUtc <= autoConfirmCutoff)
                             || (t.Session.Status == SessionStatus.Cancelled
                                 && t.Session.CancelledAt != null
                                 && t.Session.StartsAtUtc - t.Session.CancelledAt.Value < lateCancelWindow)
                         ))
                .Take(BatchSize)
                .ToListAsync(cancellationToken);

            foreach (var earning in heldEarnings)
            {
                if (earning.Session != null
                    && earning.Session.Status == SessionStatus.Completed
                    && earning.Session.ConfirmationStatus == SessionConfirmationStatus.Pending)
                {
                    earning.Session.AutoConfirm();
                }

                earning.Wallet.ReleaseSessionEarnings(earning.SessionId!.Value);
            }
        }

        private async Task ReleaseSessionEarningsAsync(Guid sessionId, CancellationToken cancellationToken)
        {
            var heldEarnings = await _context.TeacherWalletTransactions
                .Include(transaction => transaction.Wallet)
                    .ThenInclude(wallet => wallet.Transactions)
                .Where(transaction => transaction.Type == WalletTransactionType.SessionEarning
                    && transaction.Status == WalletTransactionStatus.Held
                    && transaction.SessionId == sessionId)
                .ToListAsync(cancellationToken);

            foreach (var earning in heldEarnings)
            {
                earning.Wallet.ReleaseSessionEarnings(sessionId);
            }
        }

        public async Task<int> CleanupOrphanedLiveRoomsAsync(CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            var cutoff = now;

            var orphanedRooms = await _context.LiveRooms
                .Include(r => r.Session)
                .Include(r => r.Participants)
                .Where(r => (r.Status == LiveRoomStatus.Live || r.Status == LiveRoomStatus.NotStarted)
                         && r.Session.EndsAtUtc <= cutoff)
                .Take(BatchSize)
                .ToListAsync(cancellationToken);

            if (orphanedRooms.Count == 0)
            {
                return 0;
            }

            foreach (var room in orphanedRooms)
            {
                if (room.Status == LiveRoomStatus.Live)
                {
                    room.End(now);

                    var openParticipants = room.Participants
                        .Where(p => p.LeftAtUtc == null)
                        .ToList();

                    foreach (var participant in openParticipants)
                    {
                        participant.Leave(now);
                    }
                }
                else if (room.Status == LiveRoomStatus.NotStarted)
                {
                    room.MarkAbandoned(now);
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
            return orphanedRooms.Count;
        }

        public async Task<int> ExpireStaleRescheduleRequestsAsync(CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            var lockHours = Math.Max(0, Math.Max(_options.InstructorLockHours, _options.LearnerLockHours));
            var lockStartsAt = now.AddHours(lockHours);

            var stale = await _context.RescheduleRequests
                .Include(request => request.Session)
                .Where(request => request.Status == RescheduleRequestStatus.Pending
                    && (request.Session.Type == SessionType.Group
                        || request.Session.Status != SessionStatus.Confirmed
                        || request.Session.EndsAtUtc <= now
                        || request.Session.StartsAtUtc < lockStartsAt))
                .Take(BatchSize)
                .ToListAsync(cancellationToken);

            if (stale.Count == 0)
            {
                return 0;
            }

            foreach (var request in stale)
            {
                request.Expire();
            }

            await _context.SaveChangesAsync(cancellationToken);
            return stale.Count;
        }

        public async Task<int> LiftExpiredBansAsync(CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;

            var expired = await _context.Instructors
                .Include(instructor => instructor.User)
                .Where(instructor => instructor.BannedAt != null
                    && instructor.BannedUntil != null
                    && instructor.BannedUntil <= now)
                .Take(BatchSize)
                .ToListAsync(cancellationToken);

            if (expired.Count == 0)
            {
                return 0;
            }

            foreach (var instructor in expired)
            {
                instructor.Unban();

                if (!instructor.User.IsActive)
                {
                    instructor.User.IsActive = true;
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
            return expired.Count;
        }

        private async Task RecordNoShowIncidentAsync(
            Domain.Entities.Session session,
            CancellationToken cancellationToken)
        {
            var alreadyRecorded = await _context.Set<InstructorIncident>()
                .AnyAsync(i => i.SessionId == session.Id && i.Type == InstructorIncidentType.NoShow, cancellationToken);

            if (alreadyRecorded)
            {
                return;
            }

            var hasPriorUnexcused = await _context.Set<InstructorIncident>()
                .AnyAsync(i => i.InstructorId == session.InstructorId && !i.IsExcused, cancellationToken);

            var incidentAction = hasPriorUnexcused
                ? InstructorIncidentAction.Escalated
                : InstructorIncidentAction.Warning;

            await _context.Set<InstructorIncident>().AddAsync(
                InstructorIncident.Create(
                    session.InstructorId,
                    session.Id,
                    InstructorIncidentType.NoShow,
                    incidentAction,
                    $"Instructor did not join session {session.Id} within the grace period."),
                cancellationToken);
        }

        private sealed record Seat(
            Guid SessionId,
            Guid LearnerId,
            bool IsPaid,
            Guid LearnerUserId);

        private sealed record Join(
            Guid SessionId,
            Guid UserId,
            ParticipantRole Role,
            DateTime JoinedAtUtc,
            DateTime? LeftAtUtc);

        private sealed record HostJoin(Guid SessionId, DateTime JoinedAtUtc);

        private sealed record AttendedKey(Guid SessionId, Guid LearnerId);
    }
}
