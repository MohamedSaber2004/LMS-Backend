using LMS.Domain.Enums;

namespace LMS.Application.Features.SupportTickets.DTOs
{
    public class SupportTicketSummaryDto
    {
        public Guid Id { get; set; }
        public string TicketNumber { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public SupportTicketCategory Category { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public SupportTicketPriority Priority { get; set; }
        public string PriorityName { get; set; } = string.Empty;
        public SupportTicketStatus Status { get; set; }
        public string StatusName { get; set; } = string.Empty;

        public Guid RequesterId { get; set; }
        public string RequesterName { get; set; } = string.Empty;
        public string? RequesterEmail { get; set; }
        public string? RequesterAvatarUrl { get; set; }
        public string RequesterRole { get; set; } = string.Empty;

        public Guid? AssignedToUserId { get; set; }
        public string? AssignedToName { get; set; }
        public string? AssignedToAvatarUrl { get; set; }

        public int? SatisfactionRating { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int MessagesCount { get; set; }
    }
}
