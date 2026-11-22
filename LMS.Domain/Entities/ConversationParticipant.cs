using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class ConversationParticipant : BaseEntity<Guid>
    {
        public Guid ConversationId { get; private set; }
        public virtual Conversation Conversation { get; private set; } = null!;

        public Guid UserId { get; private set; }
        public virtual ApplicationUser User { get; private set; } = null!;

        public long LastReadSeq { get; private set; }
        public DateTime? LastReadAt { get; private set; }

        public static ConversationParticipant Create(Guid conversationId, Guid userId)
        {
            return new ConversationParticipant
            {
                ConversationId = conversationId,
                UserId = userId
            };
        }
    }
}
