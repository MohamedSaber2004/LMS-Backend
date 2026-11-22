using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Conversations.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Conversations.Queries.GetConversationAccess
{
    public class GetConversationAccessQueryHandler
        : IRequestHandler<GetConversationAccessQuery, Result<ConversationAccessDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUser;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetConversationAccessQueryHandler(
            ILmsDbContext context,
            ICurrentUserService currentUser,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUser = currentUser;
            _localizer = localizer;
        }

        public async Task<Result<ConversationAccessDto>> Handle(
            GetConversationAccessQuery request,
            CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId == Guid.Empty)
            {
                throw new UnAuthorizedException();
            }

            var isParticipant = await _context.ConversationParticipants.AsNoTracking()
                .AnyAsync(
                    participant => participant.ConversationId == request.ConversationId
                                   && participant.UserId == userId,
                    cancellationToken);

            if (!isParticipant)
            {
                throw new ForbiddenException(LocalizationKeys.Conversations.NotParticipant);
            }

            var latestSeq = await _context.ConversationMessages.AsNoTracking()
                .Where(message => message.ConversationId == request.ConversationId)
                .MaxAsync(message => (long?)message.Seq, cancellationToken) ?? 0;

            return Result<ConversationAccessDto>.Success(
                new ConversationAccessDto
                {
                    ConversationId = request.ConversationId,
                    LatestSeq = latestSeq
                },
                _localizer[LocalizationKeys.Conversations.AccessGranted].Value);
        }
    }
}
