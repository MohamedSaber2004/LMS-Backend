using LMS.Domain.Common;
using LMS.Domain.Enums;

namespace LMS.Domain.Entities
{
    public class Conversation : BaseEntity<Guid>
    {
        public ConversationType Type { get; private set; }
        public string? DirectKey { get; private set; }

        public virtual ICollection<ConversationParticipant> Participants { get; private set; } = new List<ConversationParticipant>();
        public virtual ICollection<ConversationMessage> Messages { get; private set; } = new List<ConversationMessage>();

        public static Conversation CreateDirect(Guid firstUserId, Guid secondUserId)
        {
            return new Conversation
            {
                Type = ConversationType.Direct,
                DirectKey = BuildDirectKey(firstUserId, secondUserId)
            };
        }

        public static string BuildDirectKey(Guid firstUserId, Guid secondUserId)
        {
            return firstUserId.CompareTo(secondUserId) <= 0
                ? $"{firstUserId:N}:{secondUserId:N}"
                : $"{secondUserId:N}:{firstUserId:N}";
        }
    }
}
