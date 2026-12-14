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
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace LMS.Application.Features.Sessions.Commands.CreateGroupSession
{
    public class CreateGroupSessionCommandHandler : IRequestHandler<CreateGroupSessionCommand, Result<SessionDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;
        private readonly SchedulingOptions _scheduling;

        public CreateGroupSessionCommandHandler(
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
            CreateGroupSessionCommand request,
            CancellationToken cancellationToken)
        {
            var instructorId = await ActorOwnership.ResolveInstructorIdAsync(
                    _context, _currentUserService.UserId, cancellationToken)
                ?? throw new ForbiddenException(
                    LocalizationKeys.Availability.InstructorNotFound, _currentUserService.UserId);

            var instructor = await _context.Instructors
                .AsNoTracking()
                .Include(item => item.User)
                .FirstOrDefaultAsync(item => item.Id == instructorId, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Availability.InstructorNotFound);

            var durationMinutes = SessionsValidation.ResolveDurationMinutes(request.DurationMinutes);
            var startsAtUtc = request.StartsAtUtc!.Value;

            // if (startsAtUtc < DateTime.UtcNow.AddHours(_scheduling.GroupCreateMinLeadHours))
            // {
            //     throw new BadRequestException(
            //         $"Group session must be scheduled at least {_scheduling.GroupCreateMinLeadHours} hours in advance.");
            // }

            var endsAtUtc = startsAtUtc.AddMinutes(durationMinutes);
            var seatCapacity = request.SeatCapacity ?? _scheduling.GroupSessionSeatCapacity;

            var session = Session.Create(
                instructorId: instructorId,
                type: SessionType.Group,
                startsAtUtc: startsAtUtc,
                endsAtUtc: endsAtUtc,
                price: 0m,
                title: request.Title?.Trim(),
                seatCapacity: seatCapacity,
                durationMinutes: durationMinutes,
                isTrial: false,
                hourlyRateSnapshot: instructor.HourlyRate,
                commissionRateSnapshot: instructor.CommissionRate);

            await _context.LiveRooms.AddAsync(
                LiveRoom.Create(session.Id, instructor.UserId), cancellationToken);

            await _context.Sessions.AddAsync(session, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<SessionDto>.Success(
                SessionMapper.ToDto(session, instructor.User.FullName),
                _localizer[
                    LocalizationKeys.Sessions.GroupSlotCreatedSuccess,
                    session.StartsAtUtc.ToString("yyyy-MM-dd HH:mm"),
                    _scheduling.GroupJoinCutoffHours].Value);
        }
    }
}
