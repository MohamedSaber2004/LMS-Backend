using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Common.Options;
using LMS.Application.Features.Sessions.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace LMS.Application.Features.Sessions.Commands.CreateBooking
{
    public class CreateBookingCommandHandler
        : IRequestHandler<CreateBookingCommand, Result<SessionDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;
        private readonly SchedulingOptions _scheduling;

        public CreateBookingCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IOptions<SchedulingOptions> options,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
            _scheduling = options.Value;
        }

        public async Task<Result<SessionDto>> Handle(
            CreateBookingCommand request,
            CancellationToken cancellationToken)
        {
            var learnerId = await ActorOwnership.ResolveLearnerIdAsync(
                    _context, _currentUserService.UserId, cancellationToken)
                ?? throw new ForbiddenException(
                    LocalizationKeys.ExceptionMessages.LearnerProfileMissing, _currentUserService.UserId);

            var instructor = await _context.Instructors
                .AsNoTracking()
                .Include(item => item.User)
                .FirstOrDefaultAsync(
                    item => item.Id == request.InstructorId, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Availability.InstructorNotFound);

            var durationMinutes = SessionsValidation.ResolveDurationMinutes(request.DurationMinutes);

            var pick = await SessionsValidation.ResolveRequestedWindowAsync(
                _context,
                request.InstructorId,
                learnerId,
                request.StartsAtUtc!.Value,
                durationMinutes,
                _scheduling,
                cancellationToken);

            if (pick.Status != BookingSlotStatus.Bookable)
            {
                throw new NotFoundException(LocalizationKeys.Sessions.SlotNotFound);
            }

            var isTrial = request.Type == SessionType.OneToOne
                && await SessionsValidation.HasFreeTrialAsync(_context, learnerId, cancellationToken);
            decimal sessionPrice = 0m;
            decimal effectiveHourlyRate = instructor.HourlyRate;
            LearnerPackage? package = null;

            if (!isTrial)
            {
                var requiredSessions = SessionsValidation.ResolveSessionCredits(durationMinutes);
                var requiredHours = SessionsValidation.ResolveSessionHours(durationMinutes);

                package = await _context.LearnerPackages
                    .Where(lp => lp.LearnerId == learnerId
                        && lp.IsActive
                        && lp.Type == request.Type
                        && lp.RemainingSessions >= requiredSessions)
                    .OrderBy(lp => lp.CreatedAt)
                    .FirstOrDefaultAsync(cancellationToken)
                    ?? throw new BadRequestException(LocalizationKeys.Sessions.InsufficientPackageHours);

                if (package.PackageTierId.HasValue)
                {
                    var isAssignedToTier = await _context.PackageTierInstructors
                        .AsNoTracking()
                        .AnyAsync(pti => pti.PackageTierId == package.PackageTierId.Value
                            && pti.InstructorId == request.InstructorId, cancellationToken);

                    if (!isAssignedToTier)
                    {
                        throw new BadRequestException("The selected instructor is not assigned to your active package.");
                    }

                    effectiveHourlyRate = package.HourlyRateSnapshot;
                }

                sessionPrice = effectiveHourlyRate * requiredHours;
                package.DeductSessions(requiredSessions);
            }

            var seatCapacity = request.Type == SessionType.Group
                ? _scheduling.GroupSessionSeatCapacity
                : 1;

            var session = Session.Create(
                request.InstructorId,
                request.Type,
                pick.StartsAtUtc,
                pick.EndsAtUtc,
                sessionPrice,
                title: isTrial ? _localizer[LocalizationKeys.Sessions.FreeTrialLessonTitle].Value : null,
                seatCapacity: seatCapacity,
                durationMinutes: durationMinutes,
                isTrial: isTrial,
                hourlyRateSnapshot: effectiveHourlyRate,
                commissionRateSnapshot: instructor.CommissionRate);

            var booking = SessionBooking.Create(session.Id, learnerId);

            var now = DateTime.UtcNow;

            if (!isTrial)
            {
                booking.MarkPaid(now);
                session.MarkPaid(now);

                await SessionEarnings.HoldAsync(
                    _context,
                    session,
                    booking.Id,
                    sessionPrice,
                    instructor.CommissionRate,
                    cancellationToken);
            }

            session.ReserveSeat();

            var room = await _context.LiveRooms
                .FirstOrDefaultAsync(item => item.SessionId == session.Id, cancellationToken);

            if (room == null)
            {
                await _context.LiveRooms.AddAsync(
                    LiveRoom.Create(session.Id, instructor.UserId), cancellationToken);
            }

            await _context.Sessions.AddAsync(session, cancellationToken);
            await _context.SessionBookings.AddAsync(booking, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            var message = isTrial
                ? _localizer[LocalizationKeys.Sessions.BookingTrialReadySuccess].Value
                : request.Type == SessionType.Group
                    ? _localizer[
                        LocalizationKeys.Sessions.GroupSlotCreatedSuccess,
                        session.StartsAtUtc.ToString("yyyy-MM-dd HH:mm"),
                        _scheduling.GroupJoinCutoffHours].Value
                    : _localizer[LocalizationKeys.Sessions.BookingCreatedSuccess].Value;

            return Result<SessionDto>.Success(
                SessionMapper.ToDto(
                    session,
                    instructor.User?.FullName ?? string.Empty,
                    booking,
                    instructorProfilePictureUrl: instructor.User?.ProfilePictureUrl),
                message,
                StatusCodes.Status201Created);
        }
    }
}
