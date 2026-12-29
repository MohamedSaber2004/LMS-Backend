using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Domain.Entities;
using LMS.Application.Features.Sessions.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Sessions.Queries.GetSessionParticipants
{
    public class GetSessionParticipantsQueryHandler
        : IRequestHandler<GetSessionParticipantsQuery, Result<IReadOnlyCollection<SessionParticipantDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetSessionParticipantsQueryHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<IReadOnlyCollection<SessionParticipantDto>>> Handle(
            GetSessionParticipantsQuery request,
            CancellationToken cancellationToken)
        {
            var instructorId = await ActorOwnership.ResolveInstructorIdAsync(
                _context, _currentUserService.UserId, cancellationToken)
                ?? throw new ForbiddenException(LocalizationKeys.ExceptionMessages.Forbidden);

            var session = await _context.Sessions
                .AsNoTracking()
                .Include(s => s.Bookings)
                    .ThenInclude(b => b.Learner)
                        .ThenInclude(l => l.User)
                .Include(s => s.Attendances)
                .FirstOrDefaultAsync(s => s.Id == request.SessionId, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Sessions.SessionNotFound);

            if (session.InstructorId != instructorId)
            {
                throw new ForbiddenException(LocalizationKeys.ExceptionMessages.Forbidden);
            }

            var ratedLearnerIds = (await _context.Set<LearnerReview>()
                .AsNoTracking()
                .Where(r => r.SessionId == session.Id)
                .Select(r => r.LearnerId)
                .ToListAsync(cancellationToken))
                .ToHashSet();

            var participants = SessionMapper.ToParticipants(session, ratedLearnerIds);

            return Result<IReadOnlyCollection<SessionParticipantDto>>.Success(
                participants,
                _localizer[LocalizationKeys.Sessions.ParticipantsRetrieved].Value);
        }
    }
}

