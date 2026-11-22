using LMS.API.Services;
using LMS.Application.Common.Exceptions;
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

            var currentLastReadSeq = await _context.ConversationParticipants.AsNoTracking()
                .Where(participant => participant.ConversationId == request.ConversationId
                                      && participant.UserId == readerUserId)
                .Select(participant => (long?)participant.LastReadSeq)
                .FirstOrDefaultAsync(cancellationToken);

            if (currentLastReadSeq is null)
            {
                throw new ForbiddenException(LocalizationKeys.Conversations.NotParticipant);
            }

            var latestSeq = await _context.ConversationMessages.AsNoTracking()
                .Where(message => message.ConversationId == request.ConversationId)
                .MaxAsync(message => (long?)message.Seq, cancellationToken) ?? 0;

            var targetSeq = Math.Min(request.LastReadSeq, latestSeq);

            if (targetSeq <= currentLastReadSeq.Value)
            {
                return Result<ReadChangedDto>.Success(
                    BuildDto(request.ConversationId, readerUserId, currentLastReadSeq.Value),
                    _localizer[LocalizationKeys.Conversations.MarkedRead].Value);
            }

            var readAt = DateTime.UtcNow;
            await _context.ConversationParticipants
                .Where(participant => participant.ConversationId == request.ConversationId
                                      && participant.UserId == readerUserId
                                      && participant.LastReadSeq < targetSeq)
                .ExecuteUpdateAsync(
                    setters => setters
                        .SetProperty(participant => participant.LastReadSeq, targetSeq)
                        .SetProperty(participant => participant.LastReadAt, (DateTime?)readAt),
                    cancellationToken);

            try
            {
                await _notifier.ReadChangedAsync(
                    request.ConversationId, readerUserId, targetSeq, CancellationToken.None);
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
                                   && message.Seq > targetSeq,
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
                BuildDto(request.ConversationId, readerUserId, targetSeq),
                _localizer[LocalizationKeys.Conversations.MarkedRead].Value);
        }

        private static ReadChangedDto BuildDto(Guid conversationId, Guid userId, long lastReadSeq)
        {
            return new ReadChangedDto
            {
                ConversationId = conversationId,
                UserId = userId,
                LastReadSeq = lastReadSeq
            };
        }
    }
}
