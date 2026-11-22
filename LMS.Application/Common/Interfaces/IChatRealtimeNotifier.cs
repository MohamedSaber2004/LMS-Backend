using LMS.Application.Features.Conversations.DTOs;

namespace LMS.Application.Common.Interfaces
{
    public interface IChatRealtimeNotifier
    {
        Task MessageReceivedAsync(
            Guid conversationId,
            ConversationMessageDto message,
            CancellationToken cancellationToken);

        Task ConversationStartedAsync(
            Guid counterpartUserId,
            ConversationDto conversation,
            CancellationToken cancellationToken);

        Task ConversationUpdatedAsync(
            IReadOnlyCollection<Guid> participantUserIds,
            ConversationDto conversation,
            CancellationToken cancellationToken);

        Task UnreadChangedAsync(
            Guid userId,
            Guid conversationId,
            int unreadCount,
            CancellationToken cancellationToken);

        Task ReadChangedAsync(
            Guid conversationId,
            Guid readerUserId,
            DateTime? lastReadAt,
            CancellationToken cancellationToken);
    }
}
