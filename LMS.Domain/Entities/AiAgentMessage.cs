using LMS.Domain.Common;
using LMS.Domain.Enums;

namespace LMS.Domain.Entities
{
    public class AiAgentMessage : BaseEntity<Guid>
    {
        public Guid ConversationId { get; private set; }
        public virtual AiAgentConversation Conversation { get; private set; } = null!;

        public AiAgentMessageRole Role { get; private set; }

        public string Content { get; private set; } = null!;

        public static AiAgentMessage Ask(Guid conversationId, string question)
        {
            return new AiAgentMessage
            {
                ConversationId = conversationId,
                Role = AiAgentMessageRole.Learner,
                Content = question
            };
        }

        public static AiAgentMessage Answer(Guid conversationId, string answer)
        {
            return new AiAgentMessage
            {
                ConversationId = conversationId,
                Role = AiAgentMessageRole.Agent,
                Content = answer
            };
        }
    }
}
