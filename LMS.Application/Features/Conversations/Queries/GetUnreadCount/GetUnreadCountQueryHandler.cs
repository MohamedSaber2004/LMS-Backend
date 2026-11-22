using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Conversations.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Conversations.Queries.GetUnreadCount
{
    public class GetUnreadCountQueryHandler : IRequestHandler<GetUnreadCountQuery, Result<UnreadCountDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUser;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetUnreadCountQueryHandler(
            ILmsDbContext context,
            ICurrentUserService currentUser,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUser = currentUser;
            _localizer = localizer;
        }

        public async Task<Result<UnreadCountDto>> Handle(
            GetUnreadCountQuery request,
            CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId == Guid.Empty)
            {
                throw new UnAuthorizedException();
            }

            var unreadCount = await (
                from message in _context.ConversationMessages.AsNoTracking()
                join participant in _context.ConversationParticipants.AsNoTracking()
                    on message.ConversationId equals participant.ConversationId
                where participant.UserId == userId
                      && message.SenderUserId != userId
                      && (participant.LastReadAt == null
                          || message.CreatedAt > participant.LastReadAt)
                select message.Id)
                .CountAsync(cancellationToken);

            return Result<UnreadCountDto>.Success(
                new UnreadCountDto { UnreadCount = unreadCount },
                _localizer[LocalizationKeys.Conversations.UnreadRetrieved].Value);
        }
    }
}
