using LMS.Domain.Common;
using LMS.Domain.Enums;

namespace LMS.Domain.Entities
{
    public class ConversationMessage : BaseEntity<Guid>
    {
        public Guid ConversationId { get; private set; }
        public virtual Conversation Conversation { get; private set; } = null!;

        public Guid SenderUserId { get; private set; }
        public virtual ApplicationUser SenderUser { get; private set; } = null!;

        public string? Body { get; private set; }
        public MediaKind? MediaKind { get; private set; }
        public string? AttachmentUrl { get; private set; }
        public string? AttachmentName { get; private set; }

        public DateTime? ReadAt { get; private set; }

        public static ConversationMessage Create(
            Guid conversationId,
            Guid senderUserId,
            string? body,
            MediaKind? mediaKind,
            string? attachmentUrl,
            string? attachmentName)
        {
            return new ConversationMessage
            {
                ConversationId = conversationId,
                SenderUserId = senderUserId,
                Body = body,
                MediaKind = mediaKind,
                AttachmentUrl = attachmentUrl,
                AttachmentName = attachmentName
            };
        }
    }
}
