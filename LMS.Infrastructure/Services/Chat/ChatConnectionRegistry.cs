using LMS.Application.Common.Interfaces;
using System.Collections.Concurrent;

namespace LMS.Infrastructure.Services.Chat
{
    public sealed class ChatConnectionRegistry : IChatConnectionRegistry
    {
        private readonly ConcurrentDictionary<string, Guid> _byConnection = new(StringComparer.Ordinal);
        private readonly ConcurrentDictionary<Guid, ConcurrentDictionary<string, byte>> _byUser = new();

        public void Add(Guid userId, string connectionId)
        {
            if (userId == Guid.Empty || string.IsNullOrWhiteSpace(connectionId))
            {
                return;
            }

            _byConnection[connectionId] = userId;
            _byUser
                .GetOrAdd(userId, _ => new ConcurrentDictionary<string, byte>(StringComparer.Ordinal))
                .TryAdd(connectionId, 0);
        }

        public void Remove(string connectionId)
        {
            if (string.IsNullOrWhiteSpace(connectionId)
                || !_byConnection.TryRemove(connectionId, out var userId))
            {
                return;
            }

            if (_byUser.TryGetValue(userId, out var connections))
            {
                connections.TryRemove(connectionId, out _);
            }
        }

        public bool IsOnline(Guid userId)
        {
            return userId != Guid.Empty
                && _byUser.TryGetValue(userId, out var connections)
                && !connections.IsEmpty;
        }
    }
}
