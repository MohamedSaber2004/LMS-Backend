using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Sessions.Commands.AdminCancelSession
{
    public class AdminCancelSessionCommand : IRequest<Result<string>>
    {
        public Guid SessionId { get; set; }
        public string? Reason { get; set; }
    }

    public class AdminCancelSessionCommandHandler : IRequestHandler<AdminCancelSessionCommand, Result<string>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public AdminCancelSessionCommandHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<string>> Handle(
            AdminCancelSessionCommand request,
            CancellationToken cancellationToken)
        {
            var session = await _context.Sessions
                .Include(s => s.Bookings)
                .FirstOrDefaultAsync(s => s.Id == request.SessionId, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Sessions.SessionNotFound);

            if (session.Status == SessionStatus.Cancelled)
            {
                throw new BadRequestException(LocalizationKeys.Sessions.SessionNotCancellable);
            }

            session.Cancel(null, request.Reason ?? "Cancelled by platform administrator.");

            var paidBookings = session.Bookings
                .Where(b => b.IsPaid && b.Status == BookingStatus.Confirmed)
                .ToList();

            foreach (var booking in paidBookings)
            {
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
                        ? $"Refunded {sessionsToRefund} session(s) for admin-cancelled session {session.Id} with {LearnerPackage.ExpiredPackageRefundGraceDays}-day rebooking grace period."
                        : $"Refunded {sessionsToRefund} session(s) for admin-cancelled session {session.Id}.";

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
            }

            if (paidBookings.Count > 0)
            {
                var wallet = await _context.TeacherWallets
                    .Include(w => w.Transactions)
                    .FirstOrDefaultAsync(w => w.InstructorId == session.InstructorId, cancellationToken);

                wallet?.ReverseSessionEarnings(session.Id);
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Result<string>.Success(
                "Session cancelled successfully by administrator.",
                _localizer[LocalizationKeys.AdminManagement.SessionCancelledSuccess].Value);
        }
    }
}
