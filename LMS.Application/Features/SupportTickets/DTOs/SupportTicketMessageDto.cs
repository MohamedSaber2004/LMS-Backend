namespace LMS.Application.Features.SupportTickets.DTOs
{
    public class SupportTicketMessageDto
    {
        public Guid Id { get; set; }
        public Guid TicketId { get; set; }
        public Guid SenderId { get; set; }
        public string SenderName { get; set; } = string.Empty;
        public string? SenderAvatarUrl { get; set; }
        public string SenderRole { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public bool IsInternalNote { get; set; }
        public DateTime CreatedAt { get; set; }
        public IReadOnlyCollection<SupportTicketAttachmentDto> Attachments { get; set; } = Array.Empty<SupportTicketAttachmentDto>();
    }
}
