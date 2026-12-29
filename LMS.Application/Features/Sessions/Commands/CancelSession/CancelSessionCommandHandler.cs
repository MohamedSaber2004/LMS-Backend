using System.Collections.Generic;
using FluentValidation.Results;
using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Common.Options;
using LMS.Application.Common.Services;
using LMS.Application.Features.Sessions.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace LMS.Application.Features.Sessions.Commands.CancelSession
{
    public class CancelSessionCommandHandler
        : IRequestHandler<CancelSessionCommand, Result<SessionDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;
        private readonly IInstructorBanJobScheduler _banJobScheduler;
        private readonly SchedulingOptions _scheduling;

        public CancelSessionCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer,
            IInstructorBanJobScheduler banJobScheduler,
            IOptions<SchedulingOptions> schedulingOptions)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
            _banJobScheduler = banJobScheduler;
            _scheduling = schedulingOptions.Value;
        }

        public async Task<Result<SessionDto>> Handle(
            CancelSessionCommand request,
            CancellationToken cancellationToken)
        {
            var session = await _context.Sessions
                .Include(item => item.Instructor)
                    .ThenInclude(instructor => instructor.User)
                .Include(item => item.Bookings)
                .FirstOrDefaultAsync(item => item.Id == request.Id, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Sessions.SessionNotFound);

            var liveRoom = await _context.LiveRooms
                .FirstOrDefaultAsync(r => r.SessionId == session.Id, cancellationToken);
            if (liveRoom != null && liveRoom.Status == LiveRoomStatus.Live)
            {
                throw new ValidationException(new List<ValidationFailure>
                {
                    new("LiveRoom", _localizer[LocalizationKeys.LiveClasses.CannotCancelWhileLive].Value)
                });
            }

            var actor = await SessionGuards.ResolveActorAsync(
                _context, _currentUserService, session, cancellationToken);

            var actorUserId = _currentUserService.UserId;

            if (actor == SessionActor.Teacher)
            {
                var isLateCancellation = !SessionsValidation.IsOutsideLock(
                    session.StartsAtUtc, _scheduling.InstructorLockHours);

                if (isLateCancellation)
                {
                    var hasPriorUnexcused = await _context.Set<InstructorIncident>()
                        .AnyAsync(i => i.InstructorId == session.InstructorId && !i.IsExcused, cancellationToken);

                    var incidentAction = hasPriorUnexcused
                        ? InstructorIncidentAction.Escalated
                        : InstructorIncidentAction.Warning;

                    await _context.Set<InstructorIncident>().AddAsync(
                        InstructorIncident.Create(
                            session.InstructorId,
                            session.Id,
                            InstructorIncidentType.LateCancellation,
                            incidentAction,
                            request.Reason),
                        cancellationToken);
                }

                var banPolicy = await InstructorBanPolicyResolver.ResolveAsync(_context, cancellationToken);

                if (banPolicy.AutoBanEnabled && session.Instructor.RecordCancellationException())
                {
                    session.Instructor.Ban(
                        $"Instructor cancelled session {session.Id}",
                        DateTime.UtcNow.AddHours(banPolicy.DurationHours));
                    session.Instructor.User.IsActive = false;
                    _banJobScheduler.ScheduleUnban(
                        session.Instructor.Id,
                        TimeSpan.FromHours(banPolicy.DurationHours));
                }

                foreach (var booking in HeldBookings(session))
                {
                    booking.Cancel(actorUserId, request.Reason);
                    session.ReleaseSeat();
                    await RefundSeatAsync(session, booking, cancellationToken);
                }

                session.Cancel(actorUserId, request.Reason);
                await ReverseHeldEarningsAsync(session, cancellationToken);
            }
            else
            {
                var learnerId = await ActorOwnership.ResolveLearnerIdAsync(
                        _context, actorUserId, cancellationToken)
                    ?? throw new ForbiddenException(
                        LocalizationKeys.ExceptionMessages.LearnerProfileMissing, actorUserId);

                var booking = session.Bookings.FirstOrDefault(item =>
                    item.LearnerId == learnerId && Held(item));

                if (booking is null)
                {
                    throw new ForbiddenException(LocalizationKeys.ExceptionMessages.Forbidden);
                }

                var isLateCancellation = !SessionsValidation.IsOutsideLock(
                    session.StartsAtUtc, _scheduling.LearnerLockHours);

                booking.Cancel(actorUserId, request.Reason);
                session.ReleaseSeat();

                if (!isLateCancellation)
                {
                    await RefundSeatAsync(session, booking, cancellationToken);
                }

                if (!session.Bookings.Any(Held))
                {
                    session.Cancel(actorUserId, request.Reason);
                    if (!isLateCancellation)
                    {
                        await ReverseHeldEarningsAsync(session, cancellationToken);
                    }
                }
            }

            await _context.SaveChangesAsync(cancellationToken);

            var myBooking = actor == SessionActor.Learner
                ? session.Bookings.FirstOrDefault(item => item.CancelledByUserId == actorUserId)
                : null;

            return Result<SessionDto>.Success(
                SessionMapper.ToDto(
                    session,
                    session.Instructor?.User?.FullName ?? string.Empty,
                    myBooking,
                    instructorProfilePictureUrl: session.Instructor?.User?.ProfilePictureUrl),
                _localizer[LocalizationKeys.Sessions.SessionCancelledSuccess].Value);
        }

        private static IEnumerable<SessionBooking> HeldBookings(Session session)
            => session.Bookings.Where(Held).ToArray();

        private static bool Held(SessionBooking booking)
            => booking.Status == BookingStatus.Confirmed;

        private async Task RefundSeatAsync(
            Session session,
            SessionBooking booking,
            CancellationToken cancellationToken)
        {
            if (!booking.IsPaid)
            {
                return;
            }

            var sessionsToRefund = session.Credits;
            var package = await _context.LearnerPackages
                .Where(lp => lp.LearnerId == booking.LearnerId && lp.Type == session.Type)
                .OrderByDescending(lp => lp.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);

            if (package is not null)
            {
                var nowUtc = DateTime.UtcNow;
                var wasExpired = package.IsExpired || package.ExpiresAtUtc <= nowUtc;

                if (wasExpired)
                {
                    package.RefundSessionsAfterExpiry(sessionsToRefund, nowUtc);
                }
                else
                {
                    package.RefundSessions(sessionsToRefund);
                }

                var description = wasExpired
                    ? $"Refunded {sessionsToRefund} session(s) for cancelled session {session.Id} with {LearnerPackage.ExpiredPackageRefundGraceDays}-day rebooking grace period."
                    : $"Refunded {sessionsToRefund} session(s) for cancelled session {session.Id}.";

                await _context.PackageCreditTransactions.AddAsync(
                    PackageCreditTransaction.Create(
                        package.Id,
                        booking.LearnerId,
                        CreditTransactionType.CancellationRefund,
                        sessionsToRefund,
                        package.RemainingSessions,
                        sessionsToRefund * 0.5m * package.HourlyRateSnapshot,
                        description,
                        sessionId: session.Id,
                        sessionBookingId: booking.Id,
                        occurredAtUtc: nowUtc),
                    cancellationToken);
            }

            var wallet = await HeldEarningsWalletAsync(session, cancellationToken);
            wallet?.ReverseSeatEarnings(booking.Id);
        }

        private async Task ReverseHeldEarningsAsync(
            Session session,
            CancellationToken cancellationToken)
        {
            var wallet = await HeldEarningsWalletAsync(session, cancellationToken);
            wallet?.ReverseSessionEarnings(session.Id);
        }

        private Task<TeacherWallet?> HeldEarningsWalletAsync(
            Session session,
            CancellationToken cancellationToken)
        {
            return _context.TeacherWallets
                .Include(w => w.Transactions)
                .FirstOrDefaultAsync(w => w.InstructorId == session.InstructorId, cancellationToken);
        }
    }
}
