using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class SupportTicketAttachment : BaseEntity<Guid>
    {
        public Guid TicketId { get; private set; }
        public virtual SupportTicket Ticket { get; private set; } = null!;

        public Guid? MessageId { get; private set; }
        public virtual SupportTicketMessage? Message { get; private set; }

        public string FileName { get; private set; } = string.Empty;
        public string FileUrl { get; private set; } = string.Empty;
        public long FileSize { get; private set; }
        public string FileType { get; private set; } = string.Empty;

        public static SupportTicketAttachment Create(
            Guid ticketId,
            string fileName,
            string fileUrl,
            long fileSize,
            string fileType,
            Guid? messageId = null,
            string createdBy = "")
        {
            var attachment = new SupportTicketAttachment
            {
                TicketId = ticketId,
                MessageId = messageId,
                FileName = fileName,
                FileUrl = fileUrl,
                FileSize = fileSize,
                FileType = fileType
            };
            attachment.MarkAsCreated(createdBy);
            return attachment;
        }
    }
}
