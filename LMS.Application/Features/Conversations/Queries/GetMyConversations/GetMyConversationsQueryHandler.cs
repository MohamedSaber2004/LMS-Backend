using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Conversations.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Conversations.Queries.GetMyConversations
{
    public class GetMyConversationsQueryHandler
        : IRequestHandler<GetMyConversationsQuery, Result<PagginatedResult<ConversationDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUser;
        private readonly IChatConnectionRegistry _connections;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetMyConversationsQueryHandler(
            ILmsDbContext context,
            ICurrentUserService currentUser,
            IChatConnectionRegistry connections,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUser = currentUser;
            _connections = connections;
            _localizer = localizer;
        }

        public async Task<Result<PagginatedResult<ConversationDto>>> Handle(
            GetMyConversationsQuery request,
            CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId == Guid.Empty)
            {
                throw new UnAuthorizedException();
            }

            var pageNumber = request.PageNumber < 1
                ? PagginatedResult<ConversationDto>.DefaultPageNumber
                : request.PageNumber;
            var pageSize = request.PageSize < 1
                ? PagginatedResult<ConversationDto>.DefaultPageSize
                : Math.Min(request.PageSize, PagginatedResult<ConversationDto>.MaxPageSize);

            var query = _context.ConversationParticipants.AsNoTracking()
                .Where(participant => participant.UserId == userId
                    && participant.Conversation.Participants.Any(other => other.UserId != userId))
                .Select(participant => new
                {
                    participant.ConversationId,
                    participant.Conversation.CreatedAt,
                    LastActivityAt = participant.Conversation.Messages
                        .Max(message => (DateTime?)message.CreatedAt)
                        ?? participant.Conversation.CreatedAt
                });

            var totalCount = await query.CountAsync(cancellationToken);

            var rows = await query
                .OrderByDescending(row => row.LastActivityAt)
                .ThenByDescending(row => row.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var conversationIds = rows.Select(row => row.ConversationId).ToList();
            var conversations = await ConversationDtoBuilder.BuildAsync(
                _context, _connections, userId, conversationIds,
                RequestTimeZoneContext.Current, cancellationToken);

            var items = rows
                .Where(row => conversations.ContainsKey(row.ConversationId))
                .Select(row => conversations[row.ConversationId])
                .ToList();

            var page = PagginatedResult<ConversationDto>.Create(
                items, totalCount, pageNumber, pageSize);

            return Result<PagginatedResult<ConversationDto>>.Success(
                page,
                _localizer[LocalizationKeys.Conversations.Retrieved].Value);
        }
    }
}
