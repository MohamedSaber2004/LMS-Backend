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
using Microsoft.Extensions.Logging;

namespace LMS.Application.Features.Conversations.Commands.MarkRead
{
    public class MarkReadCommandHandler : IRequestHandler<MarkReadCommand, Result<ReadChangedDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUser;
        private readonly IChatRealtimeNotifier _notifier;
        private readonly IStringLocalizer<Messages> _localizer;
        private readonly ILogger<MarkReadCommandHandler> _logger;

        public MarkReadCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUser,
            IChatRealtimeNotifier notifier,
            IStringLocalizer<Messages> localizer,
            ILogger<MarkReadCommandHandler> logger)
        {
            _context = context;
            _currentUser = currentUser;
            _notifier = notifier;
            _localizer = localizer;
            _logger = logger;
        }

        public async Task<Result<ReadChangedDto>> Handle(
            MarkReadCommand request,
            CancellationToken cancellationToken)
        {
            var readerUserId = _currentUser.UserId;
            if (readerUserId == Guid.Empty)
            {
                throw new UnAuthorizedException();
            }

            var participant = await _context.ConversationParticipants.AsNoTracking()
                .Where(participant => participant.ConversationId == request.ConversationId
                                      && participant.UserId == readerUserId)
                .Select(participant => new { participant.LastReadAt })
                .FirstOrDefaultAsync(cancellationToken);

            if (participant is null)
            {
                throw new ForbiddenException(LocalizationKeys.Conversations.NotParticipant);
            }

            var currentLastReadAt = participant.LastReadAt;

            var latestMessageAt = await _context.ConversationMessages.AsNoTracking()
                .Where(message => message.ConversationId == request.ConversationId)
                .MaxAsync(message => (DateTime?)message.CreatedAt, cancellationToken);

            var readAt = DateTime.UtcNow;

            await _context.ConversationMessages
                .Where(message => message.ConversationId == request.ConversationId
                                  && message.SenderUserId != readerUserId
                                  && message.ReadAt == null)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(
                        message => message.ReadAt, (DateTime?)readAt),
                    cancellationToken);

            if (!latestMessageAt.HasValue
                || (currentLastReadAt.HasValue && latestMessageAt.Value <= currentLastReadAt.Value))
            {
                return Result<ReadChangedDto>.Success(
                    BuildDto(request.ConversationId, readerUserId, currentLastReadAt),
                    _localizer[LocalizationKeys.Conversations.MarkedRead].Value);
            }

            var lastReadAt = latestMessageAt.Value;

            await _context.ConversationParticipants
                .Where(participant => participant.ConversationId == request.ConversationId
                                      && participant.UserId == readerUserId
                                      && (participant.LastReadAt == null
                                          || participant.LastReadAt < lastReadAt))
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(
                        participant => participant.LastReadAt, (DateTime?)lastReadAt),
                    cancellationToken);

            try
            {
                await _notifier.ReadChangedAsync(
                    request.ConversationId, readerUserId, lastReadAt, CancellationToken.None);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                _logger.LogWarning(
                    exception,
                    "Failed to push read state {ConversationId} for user {UserId}",
                    request.ConversationId,
                    readerUserId);
            }

            try
            {
                var unreadCount = await _context.ConversationMessages.AsNoTracking()
                    .CountAsync(
                        message => message.ConversationId == request.ConversationId
                                   && message.SenderUserId != readerUserId
                                   && message.CreatedAt > lastReadAt,
                        CancellationToken.None);

                await _notifier.UnreadChangedAsync(
                    readerUserId, request.ConversationId, unreadCount, CancellationToken.None);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                _logger.LogWarning(
                    exception,
                    "Failed to push unread count after read {ConversationId} for user {UserId}",
                    request.ConversationId,
                    readerUserId);
            }

            return Result<ReadChangedDto>.Success(
                BuildDto(request.ConversationId, readerUserId, lastReadAt),
                _localizer[LocalizationKeys.Conversations.MarkedRead].Value);
        }

        private static ReadChangedDto BuildDto(Guid conversationId, Guid userId, DateTime? lastReadAt)
        {
            return new ReadChangedDto
            {
                ConversationId = conversationId,
                UserId = userId,
                LastReadAt = DateTimeHelper.FormatUtc(lastReadAt)
            };
        }
    }
}
