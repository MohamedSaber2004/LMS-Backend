using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Options;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Sessions
{
    internal static class SessionsValidation
    {
        public static int ResolveDurationMinutes(AcademicSessionDuration duration)
            => (int)duration is 25 or 50 ? (int)duration : 50;

        public static decimal ResolveSessionHours(int durationMinutes)
            => durationMinutes / 60m;

        public static int ResolveSessionCredits(int durationMinutes)
            => (int)Math.Ceiling(durationMinutes / 30m);

        public static async Task<bool> HasFreeTrialAsync(
            ILmsDbContext context,
            Guid learnerId,
            CancellationToken cancellationToken)
        {
            return await RemainingFreeTrialsAsync(context, learnerId, cancellationToken) > 0;
        }

        public static async Task<int> RemainingFreeTrialsAsync(
            ILmsDbContext context,
            Guid learnerId,
            CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;
            var period = await ResolveCurrentTrialPeriodAsync(context, now, cancellationToken);

            return await RemainingFreeTrialsAsync(context, learnerId, period, cancellationToken);
        }

        public static async Task<int> RemainingFreeTrialsAsync(
            ILmsDbContext context,
            Guid learnerId,
            TrialPeriod? period,
            CancellationToken cancellationToken)
        {
            if (period is null)
            {
                return 0;
            }

            var used = await context.SessionBookings.CountAsync(
                booking => booking.LearnerId == learnerId
                    && booking.Session.IsTrial
                    && booking.Session.Status != SessionStatus.Cancelled
                    && booking.CreatedAt >= period.StartsAtUtc
                    && booking.CreatedAt < period.EndsAtUtc,
                cancellationToken);

            return Math.Max(0, period.SessionsPerLearner - used);
        }

        public static Task<TrialPeriod?> ResolveCurrentTrialPeriodAsync(
            ILmsDbContext context,
            DateTime nowUtc,
            CancellationToken cancellationToken)
        {
            return context.TrialPeriods
                .AsNoTracking()
                .Where(period => period.IsActive
                    && period.StartsAtUtc <= nowUtc
                    && period.EndsAtUtc > nowUtc)
                .OrderByDescending(period => period.StartsAtUtc)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public static async Task<BookingSlotPick> ResolveRequestedWindowAsync(
            ILmsDbContext context,
            Guid instructorId,
            Guid learnerId,
            DateTime requestedStartUtc,
            int durationMinutes,
            SchedulingOptions scheduling,
            CancellationToken cancellationToken)
        {
            var startsAtUtc = TruncateToMinutes(requestedStartUtc);

            if (!await InstructorIsBookableAsync(context, instructorId, cancellationToken))
            {
                return new BookingSlotPick { Status = BookingSlotStatus.InstructorNotBookable };
            }

            var endsAtUtc = startsAtUtc.AddMinutes(durationMinutes);
            var dayStartsUtc = startsAtUtc.Date;
            var dayEndsUtc = dayStartsUtc.AddDays(1);

            var openWindows = await context.AvailabilityInstances.AsNoTracking()
                .Where(instance => instance.InstructorId == instructorId
                    && instance.IsOpen
                    && instance.StartsAtUtc < dayEndsUtc
                    && instance.EndsAtUtc > dayStartsUtc)
                .OrderBy(instance => instance.StartsAtUtc)
                .Select(instance => new { instance.StartsAtUtc, instance.EndsAtUtc })
                .ToListAsync(cancellationToken);

            if (openWindows.Count == 0)
            {
                return new BookingSlotPick
                {
                    Status = BookingSlotStatus.NoWindowsOnDate,
                    StartsAtUtc = startsAtUtc,
                    EndsAtUtc = endsAtUtc
                };
            }

            var bounded = new BookingSlotPick
            {
                WindowCount = openWindows.Count,
                StartsAtUtc = startsAtUtc,
                EndsAtUtc = endsAtUtc,
                FirstWindowStartsAtUtc = openWindows[0].StartsAtUtc,
                LastWindowEndsAtUtc = openWindows[openWindows.Count - 1].EndsAtUtc
            };

            if (startsAtUtc <= DateTime.UtcNow)
            {
                return bounded with { Status = BookingSlotStatus.StartTimeElapsed };
            }

            if (!openWindows.Any(window => window.StartsAtUtc <= startsAtUtc && window.EndsAtUtc >= endsAtUtc))
            {
                return bounded with { Status = BookingSlotStatus.TimeOutsideAvailability };
            }

            var (blocker, breakGapMinutes) = await FindWindowBlockerAsync(
                context, instructorId, learnerId, startsAtUtc, endsAtUtc, durationMinutes, scheduling, cancellationToken);

            if (blocker != BookingBlocker.None)
            {
                return bounded with
                {
                    Status = BookingSlotStatus.RequestedTimeBlocked,
                    Blocker = blocker,
                    BreakGapMinutes = breakGapMinutes
                };
            }

            return bounded with { Status = BookingSlotStatus.Bookable };
        }

        private static DateTime TruncateToMinutes(DateTime instantUtc)
        {
            var utc = DateTimeHelper.EnsureUtc(instantUtc);
            return new DateTime(utc.Ticks - utc.Ticks % TimeSpan.TicksPerMinute, DateTimeKind.Utc);
        }

        private static async Task<(BookingBlocker Blocker, int BreakGapMinutes)> FindWindowBlockerAsync(
            ILmsDbContext context,
            Guid instructorId,
            Guid learnerId,
            DateTime startsAtUtc,
            DateTime endsAtUtc,
            int durationMinutes,
            SchedulingOptions scheduling,
            CancellationToken cancellationToken)
        {
            if (await HasInstructorOverlapAsync(context, instructorId, startsAtUtc, endsAtUtc, null, cancellationToken))
            {
                return (BookingBlocker.InstructorConflict, 0);
            }

            var instructorBlocker = await FindInstructorBreakBlockerAsync(
                context, instructorId, startsAtUtc, endsAtUtc, durationMinutes, scheduling, null, cancellationToken);

            if (instructorBlocker is not null)
            {
                return (BookingBlocker.InstructorBreak,
                    scheduling.BreakMinutesBetween(durationMinutes, instructorBlocker.Value.DurationMinutes));
            }

            if (await HasLearnerOverlapAsync(context, learnerId, startsAtUtc, endsAtUtc, null, cancellationToken))
            {
                return (BookingBlocker.LearnerConflict, 0);
            }

            var learnerBlocker = await FindLearnerBreakBlockerAsync(
                context, learnerId, startsAtUtc, endsAtUtc, durationMinutes, scheduling, null, cancellationToken);

            if (learnerBlocker is not null)
            {
                return (BookingBlocker.LearnerBreak,
                    scheduling.BreakMinutesBetween(durationMinutes, learnerBlocker.Value.DurationMinutes));
            }

            return (BookingBlocker.None, 0);
        }

        public static async Task<bool> InstructorIsBookableAsync(
            ILmsDbContext context,
            Guid instructorId,
            CancellationToken cancellationToken)
        {
            return instructorId != Guid.Empty
                && await context.Instructors.AnyAsync(
                    instructor => instructor.Id == instructorId
                        && !instructor.VacationMode
                        && instructor.User.IsActive
                        && instructor.Application != null
                        && instructor.Application.Status == InstructorApplicationStatus.Approved,
                    cancellationToken);
        }

        // A paid session holds its slot until it ends; an unpaid one holds it only until it was due to start.
        public static Task<bool> HasInstructorOverlapAsync(
            ILmsDbContext context,
            Guid instructorId,
            DateTime startsAtUtc,
            DateTime endsAtUtc,
            Guid? excludedSessionId,
            CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;

            return context.Sessions.AnyAsync(
                session => session.InstructorId == instructorId
                    && ((session.Status == SessionStatus.Confirmed && session.EndsAtUtc > now)
                        || (session.Status == SessionStatus.Pending && session.StartsAtUtc > now))
                    && session.Id != excludedSessionId
                    && session.StartsAtUtc < endsAtUtc
                    && session.EndsAtUtc > startsAtUtc,
                cancellationToken);
        }

        public static Task<bool> HasLearnerOverlapAsync(
            ILmsDbContext context,
            Guid learnerId,
            DateTime startsAtUtc,
            DateTime endsAtUtc,
            Guid? excludedSessionId,
            CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;

            return context.SessionBookings.AnyAsync(
                booking => booking.LearnerId == learnerId
                    && (booking.Status == BookingStatus.Pending || booking.Status == BookingStatus.Confirmed)
                    && ((booking.Session.Status == SessionStatus.Confirmed && booking.Session.EndsAtUtc > now)
                        || (booking.Session.Status == SessionStatus.Pending && booking.Session.StartsAtUtc > now))
                    && booking.SessionId != excludedSessionId
                    && booking.Session.StartsAtUtc < endsAtUtc
                    && booking.Session.EndsAtUtc > startsAtUtc,
                cancellationToken);
        }

        public static async Task<IReadOnlyList<BusySessionWindow>> InstructorBusyWindowsAsync(
            ILmsDbContext context,
            Guid instructorId,
            DateTime rangeStartUtc,
            DateTime rangeEndUtc,
            CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;

            var windows = await context.Sessions.AsNoTracking()
                .Where(session => session.InstructorId == instructorId
                    && ((session.Status == SessionStatus.Confirmed && session.EndsAtUtc > now)
                        || (session.Status == SessionStatus.Pending && session.StartsAtUtc > now))
                    && session.StartsAtUtc < rangeEndUtc
                    && session.EndsAtUtc > rangeStartUtc)
                .Select(session => new
                {
                    session.Id,
                    session.StartsAtUtc,
                    session.EndsAtUtc,
                    session.DurationMinutes
                })
                .ToListAsync(cancellationToken);

            return windows
                .Select(window => new BusySessionWindow(
                    window.Id, window.StartsAtUtc, window.EndsAtUtc, window.DurationMinutes))
                .ToList();
        }

        public static async Task<IReadOnlyList<BusySessionWindow>> LearnerBusyWindowsAsync(
            ILmsDbContext context,
            Guid learnerId,
            DateTime rangeStartUtc,
            DateTime rangeEndUtc,
            CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;

            var windows = await context.SessionBookings.AsNoTracking()
                .Where(booking => booking.LearnerId == learnerId
                    && (booking.Status == BookingStatus.Pending || booking.Status == BookingStatus.Confirmed)
                    && ((booking.Session.Status == SessionStatus.Confirmed && booking.Session.EndsAtUtc > now)
                        || (booking.Session.Status == SessionStatus.Pending && booking.Session.StartsAtUtc > now))
                    && booking.Session.StartsAtUtc < rangeEndUtc
                    && booking.Session.EndsAtUtc > rangeStartUtc)
                .Select(booking => new
                {
                    booking.SessionId,
                    booking.Session.StartsAtUtc,
                    booking.Session.EndsAtUtc,
                    booking.Session.DurationMinutes
                })
                .ToListAsync(cancellationToken);

            return windows
                .Select(window => new BusySessionWindow(
                    window.SessionId, window.StartsAtUtc, window.EndsAtUtc, window.DurationMinutes))
                .ToList();
        }

        public static int LargestBreakMinutes(SchedulingOptions scheduling)
            => scheduling.BreakMinutes30 > scheduling.BreakMinutes60
                ? scheduling.BreakMinutes30
                : scheduling.BreakMinutes60;

        public static bool BreakIsTooShort(
            SchedulingOptions scheduling,
            int requestedDurationMinutes,
            BusySessionWindow busy,
            DateTime startsAtUtc,
            DateTime endsAtUtc)
        {
            var gap = scheduling.BreakMinutesBetween(requestedDurationMinutes, busy.DurationMinutes);

            return busy.StartsAtUtc < endsAtUtc.AddMinutes(gap)
                && busy.EndsAtUtc > startsAtUtc.AddMinutes(-gap);
        }

        public static async Task<BusySessionWindow?> FindInstructorBreakBlockerAsync(
            ILmsDbContext context,
            Guid instructorId,
            DateTime startsAtUtc,
            DateTime endsAtUtc,
            int requestedDurationMinutes,
            SchedulingOptions scheduling,
            Guid? excludedSessionId,
            CancellationToken cancellationToken)
        {
            var pad = TimeSpan.FromMinutes(LargestBreakMinutes(scheduling));

            var windows = await InstructorBusyWindowsAsync(
                context, instructorId, startsAtUtc - pad, endsAtUtc + pad, cancellationToken);

            foreach (var window in windows)
            {
                if (window.Id == excludedSessionId)
                {
                    continue;
                }

                if (BreakIsTooShort(scheduling, requestedDurationMinutes, window, startsAtUtc, endsAtUtc))
                {
                    return window;
                }
            }

            return null;
        }

        public static async Task<BusySessionWindow?> FindLearnerBreakBlockerAsync(
            ILmsDbContext context,
            Guid learnerId,
            DateTime startsAtUtc,
            DateTime endsAtUtc,
            int requestedDurationMinutes,
            SchedulingOptions scheduling,
            Guid? excludedSessionId,
            CancellationToken cancellationToken)
        {
            var pad = TimeSpan.FromMinutes(LargestBreakMinutes(scheduling));

            var windows = await LearnerBusyWindowsAsync(
                context, learnerId, startsAtUtc - pad, endsAtUtc + pad, cancellationToken);

            foreach (var window in windows)
            {
                if (window.Id == excludedSessionId)
                {
                    continue;
                }

                if (BreakIsTooShort(scheduling, requestedDurationMinutes, window, startsAtUtc, endsAtUtc))
                {
                    return window;
                }
            }

            return null;
        }

        public static DateTime FirstBookableStartUtc(DateTime nowUtc)
            => new DateTime(
                nowUtc.Ticks - nowUtc.Ticks % TimeSpan.TicksPerMinute + TimeSpan.TicksPerMinute,
                DateTimeKind.Utc);

        public static IReadOnlyList<(DateTime StartsAtUtc, DateTime EndsAtUtc)> BookableStartPieces(
            DateTime windowStartUtc,
            DateTime windowEndUtc,
            int durationMinutes,
            SchedulingOptions scheduling,
            IReadOnlyCollection<BusySessionWindow> busyWindows,
            DateTime earliestStartUtc)
        {
            var firstStart = windowStartUtc > earliestStartUtc ? windowStartUtc : earliestStartUtc;
            var lastStart = windowEndUtc.AddMinutes(-durationMinutes);

            var pieces = new List<(DateTime StartsAtUtc, DateTime EndsAtUtc)>();

            if (firstStart > lastStart)
            {
                return pieces;
            }

            pieces.Add((firstStart, lastStart));

            foreach (var busy in busyWindows)
            {
                var gap = scheduling.BreakMinutesBetween(durationMinutes, busy.DurationMinutes);
                var blockedFrom = busy.StartsAtUtc.AddMinutes(-durationMinutes - gap);
                var blockedTo = busy.EndsAtUtc.AddMinutes(gap);

                var kept = new List<(DateTime StartsAtUtc, DateTime EndsAtUtc)>();

                foreach (var piece in pieces)
                {
                    if (blockedTo <= piece.StartsAtUtc || blockedFrom >= piece.EndsAtUtc)
                    {
                        kept.Add(piece);
                        continue;
                    }

                    if (piece.StartsAtUtc <= blockedFrom)
                    {
                        kept.Add((piece.StartsAtUtc, blockedFrom));
                    }

                    if (blockedTo <= piece.EndsAtUtc)
                    {
                        kept.Add((blockedTo, piece.EndsAtUtc));
                    }
                }

                pieces = kept;
            }

            pieces.Sort((left, right) => left.StartsAtUtc.CompareTo(right.StartsAtUtc));

            return pieces;
        }

        public readonly record struct BusySessionWindow(
            Guid Id,
            DateTime StartsAtUtc,
            DateTime EndsAtUtc,
            int DurationMinutes);

        public static bool HoldsSlot(SessionStatus status, DateTime startsAtUtc, DateTime endsAtUtc, DateTime now)
            => status switch
            {
                SessionStatus.Confirmed => endsAtUtc > now,
                SessionStatus.Pending => startsAtUtc > now,
                _ => false
            };

        public static bool IsLiveSession(Session? session) => session is not null
            && (session.Status == SessionStatus.Pending || session.Status == SessionStatus.Confirmed)
            && session.EndsAtUtc > DateTime.UtcNow;

        public static Task<bool> WindowIsInsideAvailabilityAsync(
            ILmsDbContext context,
            Guid instructorId,
            DateTime startsAtUtc,
            DateTime endsAtUtc,
            CancellationToken cancellationToken)
        {
            return context.AvailabilityInstances.AnyAsync(
                instance => instance.InstructorId == instructorId
                    && instance.IsOpen
                    && instance.StartsAtUtc <= startsAtUtc
                    && instance.EndsAtUtc >= endsAtUtc,
                cancellationToken);
        }

        public static async Task<bool> NewWindowIsFreeAsync(
            ILmsDbContext context,
            Guid sessionId,
            Guid instructorId,
            DateTime startsAtUtc,
            DateTime endsAtUtc,
            int durationMinutes,
            SchedulingOptions scheduling,
            CancellationToken cancellationToken)
        {
            if (await HasInstructorOverlapAsync(context, instructorId, startsAtUtc, endsAtUtc, sessionId, cancellationToken)
                || await FindInstructorBreakBlockerAsync(
                    context, instructorId, startsAtUtc, endsAtUtc, durationMinutes, scheduling, sessionId, cancellationToken) is not null)
            {
                return false;
            }

            var learnerIds = await context.SessionBookings
                .Where(booking => booking.SessionId == sessionId
                    && (booking.Status == BookingStatus.Pending || booking.Status == BookingStatus.Confirmed))
                .Select(booking => booking.LearnerId)
                .ToListAsync(cancellationToken);

            foreach (var learnerId in learnerIds)
            {
                if (await HasLearnerOverlapAsync(context, learnerId, startsAtUtc, endsAtUtc, sessionId, cancellationToken)
                    || await FindLearnerBreakBlockerAsync(
                        context, learnerId, startsAtUtc, endsAtUtc, durationMinutes, scheduling, sessionId, cancellationToken) is not null)
                {
                    return false;
                }
            }

            return true;
        }

        public static bool IsOutsideLock(DateTime startsAtUtc, int lockHours)
            => startsAtUtc - DateTime.UtcNow >= TimeSpan.FromHours(lockHours);

        public static async Task<bool> HasNoPendingRescheduleAsync(
            ILmsDbContext context,
            Guid sessionId,
            CancellationToken cancellationToken)
        {
            return !await context.RescheduleRequests.AnyAsync(
                request => request.SessionId == sessionId
                    && request.Status == RescheduleRequestStatus.Pending,
                cancellationToken);
        }

        public static Task<bool> InstructorOwnsSessionAsync(
            ILmsDbContext context,
            Guid sessionId,
            Guid userId,
            CancellationToken cancellationToken)
        {
            return context.Sessions.AnyAsync(
                session => session.Id == sessionId
                    && session.Instructor != null
                    && session.Instructor.UserId == userId,
                cancellationToken);
        }

        public static Task<bool> LearnerHoldsBookingOnSessionAsync(
            ILmsDbContext context,
            Guid sessionId,
            Guid userId,
            CancellationToken cancellationToken)
        {
            return context.SessionBookings.AnyAsync(
                booking => booking.SessionId == sessionId
                    && booking.Learner != null
                    && booking.Learner.UserId == userId
                    && (booking.Status == BookingStatus.Pending || booking.Status == BookingStatus.Confirmed),
                cancellationToken);
        }
    }
}
