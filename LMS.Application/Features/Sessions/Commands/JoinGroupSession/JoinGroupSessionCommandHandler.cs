using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Sessions.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Sessions.Commands.JoinGroupSession
{
    public class JoinGroupSessionCommandHandler
        : IRequestHandler<JoinGroupSessionCommand, Result<SessionDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public JoinGroupSessionCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<SessionDto>> Handle(
            JoinGroupSessionCommand request,
            CancellationToken cancellationToken)
        {
            var learnerId = await ActorOwnership.ResolveLearnerIdAsync(
                    _context, _currentUserService.UserId, cancellationToken)
                ?? throw new ForbiddenException(
                    LocalizationKeys.ExceptionMessages.LearnerProfileMissing, _currentUserService.UserId);

            var session = await _context.Sessions
                .Include(item => item.Instructor)
                    .ThenInclude(instructor => instructor.User)
                .Include(item => item.Bookings)
                .FirstOrDefaultAsync(item => item.Id == request.SessionId, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Sessions.SessionNotFound);

            var booking = session.Bookings.FirstOrDefault(item => item.LearnerId == learnerId);

            if (booking is not null && booking.HoldsSeat() && (booking.IsPaid || session.IsTrial))
            {
                return Result<SessionDto>.Success(
                    SessionMapper.ToDto(
                        session,
                        session.Instructor?.User?.FullName ?? string.Empty,
                        booking,
                        instructorProfilePictureUrl: session.Instructor?.User?.ProfilePictureUrl),
                    _localizer[LocalizationKeys.Sessions.GroupSeatReservedSuccess].Value);
            }

            if (booking is null)
            {
                booking = SessionBooking.Create(session.Id, learnerId);
                await _context.SessionBookings.AddAsync(booking, cancellationToken);
            }
            else
            {
                booking.Reopen();
            }

            var requiredSessions = session.Credits;
            var package = await _context.LearnerPackages
                .Where(lp => lp.LearnerId == learnerId
                    && lp.IsActive
                    && lp.Type == SessionType.Group
                    && lp.RemainingSessions >= requiredSessions)
                .OrderBy(lp => lp.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new BadRequestException(LocalizationKeys.Sessions.InsufficientPackageHours);

            var requiredHours = SessionsValidation.ResolveSessionHours(session.DurationMinutes);
            var grossAmount = session.Price > 0
                ? session.Price
                : session.HourlyRateSnapshot * requiredHours;

            if (package.PackageTierId.HasValue)
            {
                var isAssignedToTier = await _context.PackageTierInstructors
                    .AsNoTracking()
                    .AnyAsync(pti => pti.PackageTierId == package.PackageTierId.Value
                        && pti.InstructorId == session.InstructorId, cancellationToken);

                if (!isAssignedToTier)
                {
                    throw new BadRequestException("The selected instructor is not assigned to your active group package.");
                }

                grossAmount = package.HourlyRateSnapshot * requiredHours;
            }

            package.DeductSessions(requiredSessions);

            var now = DateTime.UtcNow;
            booking.MarkPaid(now);

            await SessionEarnings.HoldAsync(
                _context,
                session,
                booking.Id,
                grossAmount,
                session.CommissionRateSnapshot > 0
                    ? session.CommissionRateSnapshot
                    : session.Instructor.CommissionRate,
                cancellationToken);

            session.ReserveSeat();
            await _context.SaveChangesAsync(cancellationToken);

            return Result<SessionDto>.Success(
                SessionMapper.ToDto(
                    session,
                    session.Instructor?.User?.FullName ?? string.Empty,
                    booking,
                    instructorProfilePictureUrl: session.Instructor?.User?.ProfilePictureUrl),
                _localizer[LocalizationKeys.Sessions.GroupSeatReservedSuccess].Value,
                StatusCodes.Status201Created);
        }
    }
}
