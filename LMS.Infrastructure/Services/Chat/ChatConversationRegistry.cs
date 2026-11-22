using LMS.Application.Common.Interfaces;
using System.Collections.Concurrent;

namespace LMS.Infrastructure.Services.Chat
{
    public sealed class ChatConversationRegistry : IChatConversationRegistry
    {
        private readonly ConcurrentDictionary<string, ConcurrentDictionary<Guid, Guid>> _byConnection = new(StringComparer.Ordinal);
        private readonly ConcurrentDictionary<Guid, ConcurrentDictionary<string, byte>> _byConversation = new();

        public void Join(Guid conversationId, Guid userId, string connectionId)
        {
            if (conversationId == Guid.Empty || userId == Guid.Empty || string.IsNullOrWhiteSpace(connectionId))
            {
                return;
            }

            _byConnection
                .GetOrAdd(connectionId, _ => new ConcurrentDictionary<Guid, Guid>())[conversationId] = userId;

            _byConversation
                .GetOrAdd(conversationId, _ => new ConcurrentDictionary<string, byte>(StringComparer.Ordinal))
                .TryAdd(connectionId, 0);
        }

        public void Leave(Guid conversationId, string connectionId)
        {
            if (string.IsNullOrWhiteSpace(connectionId))
            {
                return;
            }

            if (_byConnection.TryGetValue(connectionId, out var conversations))
            {
                conversations.TryRemove(conversationId, out _);
            }

            if (_byConversation.TryGetValue(conversationId, out var connections))
            {
                connections.TryRemove(connectionId, out _);
            }
        }

        public void LeaveAll(string connectionId)
        {
            if (string.IsNullOrWhiteSpace(connectionId)
                || !_byConnection.TryRemove(connectionId, out var conversations))
            {
                return;
            }

            foreach (var conversationId in conversations.Keys)
            {
                if (_byConversation.TryGetValue(conversationId, out var connections))
                {
                    connections.TryRemove(connectionId, out _);
                }
            }
        }
    }
}
