namespace LMS.Application.Features.SupportTickets.DTOs
{
    public class SupportTicketAttachmentDto
    {
        public Guid Id { get; set; }
        public Guid TicketId { get; set; }
        public Guid? MessageId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string FileType { get; set; } = string.Empty;
    }
}
