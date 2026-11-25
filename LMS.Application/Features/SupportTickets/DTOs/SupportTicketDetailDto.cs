using LMS.Domain.Enums;

namespace LMS.Application.Features.SupportTickets.DTOs
{
    public class SupportTicketDetailDto
    {
        public Guid Id { get; set; }
        public string TicketNumber { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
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

        public Guid? RelatedCourseId { get; set; }
        public string? RelatedCourseTitle { get; set; }
        public Guid? RelatedLessonId { get; set; }
        public string? RelatedLessonTitle { get; set; }
        public Guid? RelatedSessionId { get; set; }

        public int? SatisfactionRating { get; set; }
        public string? SatisfactionFeedback { get; set; }

        public DateTime? FirstResponseAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public DateTime? ClosedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public IReadOnlyCollection<SupportTicketMessageDto> Messages { get; set; } = Array.Empty<SupportTicketMessageDto>();
        public IReadOnlyCollection<SupportTicketAttachmentDto> Attachments { get; set; } = Array.Empty<SupportTicketAttachmentDto>();
    }
}
