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
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Sessions.Queries.GetMySessions
{
    public class GetMySessionsQueryHandler
        : IRequestHandler<GetMySessionsQuery, Result<PagginatedResult<SessionDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetMySessionsQueryHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<PagginatedResult<SessionDto>>> Handle(
            GetMySessionsQuery request,
            CancellationToken cancellationToken)
        {
            var instructorId = await ActorOwnership.ResolveInstructorIdAsync(
                _context, _currentUserService.UserId, cancellationToken)
                ?? throw new ForbiddenException(LocalizationKeys.ExceptionMessages.Forbidden);

            var query = SessionTabFilter.Apply(
                _context.Sessions
                    .AsNoTracking()
                    .Include(session => session.Instructor)
                        .ThenInclude(instructor => instructor.User)
                    .Include(session => session.LiveRoom)
                    .Include(session => session.Bookings)
                        .ThenInclude(booking => booking.Learner)
                            .ThenInclude(learner => learner.User)
                    .Include(session => session.Attendances)
                    .Where(session => session.InstructorId == instructorId),
                request.Tab);

            var totalCount = await query.CountAsync(cancellationToken);

            var pageNumber = request.PageNumber < 1
                ? PagginatedResult<SessionDto>.DefaultPageNumber
                : request.PageNumber;
            var pageSize = request.PageSize < 1
                ? PagginatedResult<SessionDto>.DefaultPageSize
                : Math.Min(request.PageSize, PagginatedResult<SessionDto>.MaxPageSize);

            var sessions = await query
                .OrderBy(session => session.StartsAtUtc)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var sessionIds = sessions.Select(s => s.Id).ToList();
            var ratedBySession = sessionIds.Count == 0
                ? new Dictionary<Guid, HashSet<Guid>>()
                : (await _context.Set<LearnerReview>()
                    .AsNoTracking()
                    .Where(r => sessionIds.Contains(r.SessionId))
                    .Select(r => new { r.SessionId, r.LearnerId })
                    .ToListAsync(cancellationToken))
                    .GroupBy(r => r.SessionId)
                    .ToDictionary(g => g.Key, g => g.Select(x => x.LearnerId).ToHashSet());

            var items = sessions
                .Select(session => SessionMapper.ToDto(
                    session,
                    session.Instructor?.User?.FullName ?? string.Empty,
                    instructorProfilePictureUrl: session.Instructor?.User?.ProfilePictureUrl,
                    students: SessionMapper.ToParticipants(
                        session,
                        ratedBySession.GetValueOrDefault(session.Id)),
                    priceOverride: ResolveInstructorSessionPrice(session)))
                .ToArray();

            return Result<PagginatedResult<SessionDto>>.Success(
                PagginatedResult<SessionDto>.Create(items, totalCount, pageNumber, pageSize),
                _localizer[LocalizationKeys.Sessions.SessionsRetrieved].Value);
        }

        private static decimal ResolveInstructorSessionPrice(Domain.Entities.Session session)
        {
            if (session.Type != SessionType.Group)
            {
                return session.Price;
            }

            var grossTotal = session.Price * session.SeatsBooked;
            var commissionRate = session.CommissionRateSnapshot > 0
                ? session.CommissionRateSnapshot
                : session.Instructor?.CommissionRate ?? 0m;
            return Math.Round(grossTotal * (1m - (commissionRate / 100m)), 2, MidpointRounding.AwayFromZero);
        }
    }
}
