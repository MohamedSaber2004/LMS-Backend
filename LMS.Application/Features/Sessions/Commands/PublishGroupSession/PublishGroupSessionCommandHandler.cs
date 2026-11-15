using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Availability;
using LMS.Application.Features.Sessions.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Sessions.Commands.PublishGroupSession
{
    public class PublishGroupSessionCommandHandler
        : IRequestHandler<PublishGroupSessionCommand, Result<SessionDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public PublishGroupSessionCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<SessionDto>> Handle(
            PublishGroupSessionCommand request,
            CancellationToken cancellationToken)
        {
            var instructorId = await ActorOwnership.ResolveInstructorIdAsync(
                    _context, _currentUserService.UserId, cancellationToken)
                ?? throw new ForbiddenException(LocalizationKeys.ExceptionMessages.Forbidden);

            var instructor = await _context.Instructors
                .Include(item => item.User)
                .FirstOrDefaultAsync(item => item.Id == instructorId, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Availability.InstructorNotFound);

            var zone = await AvailabilityValidation.ResolveInstructorZoneAsync(
                    _context, instructorId, cancellationToken)
                ?? throw new BadRequestException(LocalizationKeys.Availability.TimezoneUnresolved);

            var durationMinutes = SessionsValidation.ResolveDurationMinutes(request.DurationMinutes);

            if (!TimezoneHelper.TryToUtc(request.Date, request.StartTime!.Value, zone, out var startsAtUtc))
            {
                throw new BadRequestException(
                    LocalizationKeys.Sessions.StartTimeNotInTimeZone,
                    request.StartTime.Value.ToString(@"hh\:mm"),
                    request.Date.ToString("yyyy-MM-dd"));
            }

            var endsAtUtc = startsAtUtc.AddMinutes(durationMinutes);

            var session = Session.Create(
                instructorId,
                SessionType.Group,
                startsAtUtc,
                endsAtUtc,
                0m,
                request.Title.Trim(),
                request.SeatCapacity,
                lessonId: null,
                durationMinutes: durationMinutes,
                isTrial: false,
                hourlyRateSnapshot: instructor.HourlyRate,
                commissionRateSnapshot: instructor.CommissionRate);

            session.Confirm();

            await _context.Sessions.AddAsync(session, cancellationToken);
            await _context.LiveRooms.AddAsync(
                LiveRoom.Create(session.Id, instructor.UserId), cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<SessionDto>.Success(
                SessionMapper.ToDto(session, instructor.User?.FullName ?? string.Empty),
                _localizer[
                    LocalizationKeys.Sessions.GroupPublishedSuccess,
                    session.StartsAtUtc.ToString("yyyy-MM-dd HH:mm"),
                    session.SeatCapacity].Value,
                StatusCodes.Status201Created);
        }
    }
}
