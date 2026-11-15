using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Sessions.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Sessions.Queries.GetGroupSessions
{
    public class GetGroupSessionsQueryHandler
        : IRequestHandler<GetGroupSessionsQuery, Result<PagginatedResult<SessionDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetGroupSessionsQueryHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<PagginatedResult<SessionDto>>> Handle(
            GetGroupSessionsQuery request,
            CancellationToken cancellationToken)
        {
            var learnerId = await ActorOwnership.ResolveLearnerIdAsync(
                    _context, _currentUserService.UserId, cancellationToken)
                ?? throw new ForbiddenException(
                    LocalizationKeys.ExceptionMessages.LearnerProfileMissing, _currentUserService.UserId);

            var query = _context.Sessions
                .AsNoTracking()
                .Include(session => session.Instructor)
                    .ThenInclude(instructor => instructor.User)
                .Include(session => session.LiveRoom)
                .Include(session => session.Bookings)
                .Where(session => session.Type == SessionType.Group);

            if (request.InstructorId.HasValue)
            {
                query = query.Where(session => session.InstructorId == request.InstructorId.Value);
            }

            query = SessionTabFilter.Apply(query, request.Tab);

            query = request.Tab == SessionTab.Upcoming
                ? query.OrderBy(session => session.StartsAtUtc)
                : query.OrderByDescending(session => session.StartsAtUtc);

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
                        && booking.Status != BookingStatus.Declined)))
                .ToArray();

            return Result<PagginatedResult<SessionDto>>.Success(
                PagginatedResult<SessionDto>.Create(items, totalCount, pageNumber, pageSize),
                _localizer[LocalizationKeys.Sessions.GroupSessionsRetrieved].Value);
        }
    }
}
