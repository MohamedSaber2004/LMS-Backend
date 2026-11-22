using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Realtime;
using LMS.Application.Features.Conversations.DTOs;
using LMS.Application.Features.Conversations.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace LMS.Infrastructure.Services.Chat
{
    public sealed class SignalRConversationNotifier : IChatRealtimeNotifier
    {
        public const string MessageReceivedMethod = "MessageReceived";
        public const string ConversationStartedMethod = "ConversationStarted";
        public const string ConversationUpdatedMethod = "ConversationUpdated";
        public const string UnreadChangedMethod = "UnreadChanged";
        public const string ReadChangedMethod = "ReadChanged";

        private readonly IHubContext<ConversationsHub> _hub;

        public SignalRConversationNotifier(IHubContext<ConversationsHub> hub)
        {
            _hub = hub;
        }

        public Task MessageReceivedAsync(
            Guid conversationId,
            ConversationMessageDto message,
            CancellationToken cancellationToken)
        {
            return _hub.Clients
                .Group(ChatGroups.Conversation(conversationId))
                .SendAsync(MessageReceivedMethod, message, cancellationToken);
        }

        public Task ConversationStartedAsync(
            Guid counterpartUserId,
            ConversationDto conversation,
            CancellationToken cancellationToken)
        {
            return _hub.Clients
                .Group(ChatGroups.User(counterpartUserId))
                .SendAsync(ConversationStartedMethod, conversation, cancellationToken);
        }

        public Task ConversationUpdatedAsync(
            IReadOnlyCollection<Guid> participantUserIds,
            ConversationDto conversation,
            CancellationToken cancellationToken)
        {
            var sends = participantUserIds
                .Distinct()
                .Select(userId => _hub.Clients
                    .Group(ChatGroups.User(userId))
                    .SendAsync(ConversationUpdatedMethod, conversation, cancellationToken));

            return Task.WhenAll(sends);
        }

        public Task UnreadChangedAsync(
            Guid userId,
            Guid conversationId,
            int unreadCount,
            CancellationToken cancellationToken)
        {
            var payload = new UnreadChangedDto
            {
                ConversationId = conversationId,
                UnreadCount = unreadCount
            };

            return _hub.Clients
                .Group(ChatGroups.User(userId))
                .SendAsync(UnreadChangedMethod, payload, cancellationToken);
        }

        public Task ReadChangedAsync(
            Guid conversationId,
            Guid readerUserId,
            DateTime? lastReadAt,
            CancellationToken cancellationToken)
        {
            var payload = new ReadChangedDto
            {
                ConversationId = conversationId,
                UserId = readerUserId,
                LastReadAt = DateTimeHelper.FormatUtc(lastReadAt)
            };

            return _hub.Clients
                .Group(ChatGroups.Conversation(conversationId))
                .SendAsync(ReadChangedMethod, payload, cancellationToken);
        }
    }
}
