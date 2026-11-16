using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class AiAgentConversation : BaseEntity<Guid>
    {
        public Guid LearnerId { get; private set; }
        public virtual Learner Learner { get; private set; } = null!;

        public Guid AiAgentId { get; private set; }
        public virtual AiAgent AiAgent { get; private set; } = null!;

        public virtual ICollection<AiAgentMessage> Messages { get; private set; } = new List<AiAgentMessage>();

        public static AiAgentConversation Create(Guid learnerId, Guid aiAgentId)
        {
            return new AiAgentConversation
            {
                LearnerId = learnerId,
                AiAgentId = aiAgentId
            };
        }
    }
}
