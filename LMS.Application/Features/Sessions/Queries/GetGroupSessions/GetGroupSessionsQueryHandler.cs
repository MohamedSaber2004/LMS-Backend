using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Common.Options;
using LMS.Application.Features.Sessions.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace LMS.Application.Features.Sessions.Queries.GetGroupSessions
{
    public class GetGroupSessionsQueryHandler
        : IRequestHandler<GetGroupSessionsQuery, Result<PagginatedResult<SessionDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;
        private readonly SchedulingOptions _scheduling;

        public GetGroupSessionsQueryHandler(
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

        public async Task<Result<PagginatedResult<SessionDto>>> Handle(
            GetGroupSessionsQuery request,
            CancellationToken cancellationToken)
        {
            var learnerId = await ActorOwnership.ResolveLearnerIdAsync(
                    _context, _currentUserService.UserId, cancellationToken)
                ?? throw new ForbiddenException(
                    LocalizationKeys.ExceptionMessages.LearnerProfileMissing, _currentUserService.UserId);

            var joinClosesAt = DateTime.UtcNow.AddHours(_scheduling.GroupJoinCutoffHours);

            var query = _context.Sessions
                .AsNoTracking()
                .Include(session => session.Instructor)
                    .ThenInclude(instructor => instructor.User)
                .Include(session => session.LiveRoom)
                .Include(session => session.Bookings)
                .Where(session => session.Type == SessionType.Group
                    && session.Status == SessionStatus.Confirmed
                    && session.StartsAtUtc > joinClosesAt
                    && session.SeatsBooked < session.SeatCapacity);

            if (request.InstructorId.HasValue)
            {
                query = query.Where(session => session.InstructorId == request.InstructorId.Value);
            }

            query = query.OrderBy(session => session.StartsAtUtc);

            var totalCount = await query.CountAsync(cancellationToken);

            var pageNumber = request.PageNumber < 1
                ? PagginatedResult<SessionDto>.DefaultPageNumber
                : request.PageNumber;
            var pageSize = request.PageSize < 1
                ? PagginatedResult<SessionDto>.DefaultPageSize
                : Math.Min(request.PageSize, PagginatedResult<SessionDto>.MaxPageSize);

            var sessions = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var items = sessions
                .Select(session => SessionMapper.ToDto(
                    session,
                    session.Instructor?.User?.FullName ?? string.Empty,
                    session.Bookings.FirstOrDefault(booking => booking.LearnerId == learnerId
                        && booking.Status != BookingStatus.Cancelled
                        && booking.Status != BookingStatus.Declined),
                    instructorProfilePictureUrl: session.Instructor?.User?.ProfilePictureUrl))
                .ToArray();

            return Result<PagginatedResult<SessionDto>>.Success(
                PagginatedResult<SessionDto>.Create(items, totalCount, pageNumber, pageSize),
                _localizer[LocalizationKeys.Sessions.GroupSessionsRetrieved].Value);
        }
    }
}
