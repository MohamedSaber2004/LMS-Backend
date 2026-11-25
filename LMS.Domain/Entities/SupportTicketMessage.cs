using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class SupportTicketMessage : BaseEntity<Guid>
    {
        public Guid TicketId { get; private set; }
        public virtual SupportTicket Ticket { get; private set; } = null!;

        public Guid SenderId { get; private set; }
        public virtual ApplicationUser Sender { get; private set; } = null!;

        public string Content { get; private set; } = string.Empty;
        public bool IsInternalNote { get; private set; }

        public virtual ICollection<SupportTicketAttachment> Attachments { get; private set; } = new List<SupportTicketAttachment>();

        public static SupportTicketMessage Create(
            Guid ticketId,
            Guid senderId,
            string content,
            bool isInternalNote = false)
        {
            var message = new SupportTicketMessage
            {
                TicketId = ticketId,
                SenderId = senderId,
                Content = content,
                IsInternalNote = isInternalNote
            };
            message.MarkAsCreated(senderId.ToString());
            return message;
        }
    }
}
