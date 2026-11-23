using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Conversations.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;

namespace LMS.Application.Features.Conversations.Commands.SendMessage
{
    public class SendMessageCommandHandler : IRequestHandler<SendMessageCommand, Result<ConversationMessageDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUser;
        private readonly IChatConnectionRegistry _connections;
        private readonly IChatRealtimeNotifier _notifier;
        private readonly IStringLocalizer<Messages> _localizer;
        private readonly ILogger<SendMessageCommandHandler> _logger;

        public SendMessageCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUser,
            IChatConnectionRegistry connections,
            IChatRealtimeNotifier notifier,
            IStringLocalizer<Messages> localizer,
            ILogger<SendMessageCommandHandler> logger)
        {
            _context = context;
            _currentUser = currentUser;
            _connections = connections;
            _notifier = notifier;
            _localizer = localizer;
            _logger = logger;
        }

        public async Task<Result<ConversationMessageDto>> Handle(
            SendMessageCommand request,
            CancellationToken cancellationToken)
        {
            var senderUserId = _currentUser.UserId;
            if (senderUserId == Guid.Empty)
            {
                throw new UnAuthorizedException();
            }

            var isParticipant = await _context.ConversationParticipants.AsNoTracking()
                .AnyAsync(
                    participant => participant.ConversationId == request.ConversationId
                                   && participant.UserId == senderUserId,
                    cancellationToken);

            if (!isParticipant)
            {
                throw new ForbiddenException(LocalizationKeys.Conversations.NotParticipant);
            }

            var attachmentUrl = Normalize(request.AttachmentUrl);

            if (attachmentUrl is not null
                && request.MediaKind.HasValue
                && ConversationAttachmentPath.TryNormalize(attachmentUrl, request.MediaKind.Value, out var storedAttachmentUrl))
            {
                attachmentUrl = storedAttachmentUrl;
            }

            var message = ConversationMessage.Create(
                request.ConversationId,
                senderUserId,
                Normalize(request.Body),
                attachmentUrl is null ? null : request.MediaKind,
                attachmentUrl,
                attachmentUrl is null ? null : Normalize(request.AttachmentName));

            await _context.ConversationMessages.AddAsync(message, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            await _context.ConversationParticipants
                .Where(participant => participant.ConversationId == request.ConversationId
                                      && participant.UserId == senderUserId
                                      && (participant.LastReadAt == null
                                          || participant.LastReadAt < message.CreatedAt))
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(
                        participant => participant.LastReadAt, (DateTime?)message.CreatedAt),
                    cancellationToken);

            var messageDto = ConversationDtoBuilder.MapMessage(message, RequestTimeZoneContext.Current);
            await NotifyAsync(request.ConversationId, senderUserId, messageDto, CancellationToken.None);

            return Result<ConversationMessageDto>.Success(
                messageDto,
                _localizer[LocalizationKeys.Conversations.MessageSent].Value);
        }

        private async Task NotifyAsync(
            Guid conversationId,
            Guid senderUserId,
            ConversationMessageDto messageDto,
            CancellationToken cancellationToken)
        {
            try
            {
                await _notifier.MessageReceivedAsync(conversationId, messageDto, cancellationToken);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                _logger.LogWarning(exception, "Failed to push chat message {MessageId}", messageDto.Id);
            }

            var participantUserIds = await _context.ConversationParticipants.AsNoTracking()
                .Where(participant => participant.ConversationId == conversationId)
                .Select(participant => participant.UserId)
                .ToListAsync(cancellationToken);

            foreach (var participantUserId in participantUserIds)
            {
                ConversationDto? conversationDto;

                try
                {
                    conversationDto = await ConversationDtoBuilder.BuildSingleAsync(
                        _context, _connections, participantUserId, conversationId,
                        RequestTimeZoneContext.Current, cancellationToken);
                }
                catch (Exception exception) when (exception is not OperationCanceledException)
                {
                    _logger.LogWarning(
                        exception,
                        "Failed to build conversation {ConversationId} for user {UserId}",
                        conversationId,
                        participantUserId);
                    continue;
                }

                if (conversationDto is null)
                {
                    continue;
                }

                try
                {
                    await _notifier.ConversationUpdatedAsync(
                        new[] { participantUserId }, conversationDto, cancellationToken);
                }
                catch (Exception exception) when (exception is not OperationCanceledException)
                {
                    _logger.LogWarning(
                        exception,
                        "Failed to push conversation update {ConversationId} to user {UserId}",
                        conversationId,
                        participantUserId);
                }

                if (participantUserId == senderUserId)
                {
                    continue;
                }

                try
                {
                    await _notifier.UnreadChangedAsync(
                        participantUserId, conversationId, conversationDto.UnreadCount, cancellationToken);
                }
                catch (Exception exception) when (exception is not OperationCanceledException)
                {
                    _logger.LogWarning(
                        exception,
                        "Failed to push unread count {ConversationId} to user {UserId}",
                        conversationId,
                        participantUserId);
                }
            }
        }

        private static string? Normalize(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
