using LMS.Domain.Common;
using LMS.Domain.Enums;

namespace LMS.Domain.Entities
{
    public class SupportTicket : BaseEntity<Guid>
    {
        public string TicketNumber { get; private set; } = string.Empty;

        public Guid RequesterId { get; private set; }
        public virtual ApplicationUser Requester { get; private set; } = null!;

        public SupportTicketCategory Category { get; private set; }
        public Guid? SupportCategoryId { get; private set; }
        public virtual SupportCategory? SupportCategory { get; private set; }

        public SupportTicketPriority Priority { get; private set; }
        public SupportTicketStatus Status { get; private set; }

        public string Subject { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;

        public Guid? AssignedToUserId { get; private set; }
        public virtual ApplicationUser? AssignedToUser { get; private set; }

        public Guid? RelatedCourseId { get; private set; }
        public Guid? RelatedLessonId { get; private set; }
        public Guid? RelatedSessionId { get; private set; }

        public int? SatisfactionRating { get; private set; }
        public string? SatisfactionFeedback { get; private set; }

        public DateTime? FirstResponseAt { get; private set; }
        public DateTime? ResolvedAt { get; private set; }
        public DateTime? ClosedAt { get; private set; }

        public virtual ICollection<SupportTicketMessage> Messages { get; private set; } = new List<SupportTicketMessage>();
        public virtual ICollection<SupportTicketAttachment> Attachments { get; private set; } = new List<SupportTicketAttachment>();

        public static SupportTicket Create(
            string ticketNumber,
            Guid requesterId,
            SupportTicketCategory category,
            SupportTicketPriority priority,
            string subject,
            string description,
            Guid? relatedCourseId = null,
            Guid? relatedLessonId = null,
            Guid? relatedSessionId = null,
            Guid? supportCategoryId = null)
        {
            var ticket = new SupportTicket
            {
                TicketNumber = ticketNumber,
                RequesterId = requesterId,
                Category = category,
                SupportCategoryId = supportCategoryId,
                Priority = priority,
                Status = SupportTicketStatus.Open,
                Subject = subject,
                Description = description,
                RelatedCourseId = relatedCourseId,
                RelatedLessonId = relatedLessonId,
                RelatedSessionId = relatedSessionId
            };
            ticket.MarkAsCreated(requesterId.ToString());
            return ticket;
        }

        public void AssignTo(Guid? agentUserId, string updatedBy)
        {
            AssignedToUserId = agentUserId;
            if (Status == SupportTicketStatus.Open && agentUserId.HasValue)
            {
                Status = SupportTicketStatus.InProgress;
            }
            MarkAsUpdated(updatedBy);
        }

        public void UpdateStatus(SupportTicketStatus newStatus, string updatedBy)
        {
            Status = newStatus;
            if (newStatus == SupportTicketStatus.Resolved && !ResolvedAt.HasValue)
            {
                ResolvedAt = AppNow;
            }
            else if (newStatus == SupportTicketStatus.Closed && !ClosedAt.HasValue)
            {
                ClosedAt = AppNow;
            }
            else if (newStatus == SupportTicketStatus.InProgress || newStatus == SupportTicketStatus.Open)
            {
                ResolvedAt = null;
                ClosedAt = null;
            }
            MarkAsUpdated(updatedBy);
        }

        public void UpdatePriority(SupportTicketPriority priority, string updatedBy)
        {
            Priority = priority;
            MarkAsUpdated(updatedBy);
        }

        public void RecordFirstResponse(DateTime respondedAt, string updatedBy)
        {
            if (!FirstResponseAt.HasValue)
            {
                FirstResponseAt = respondedAt;
                if (Status == SupportTicketStatus.Open)
                {
                    Status = SupportTicketStatus.InProgress;
                }
                MarkAsUpdated(updatedBy);
            }
        }

        public void SubmitSatisfaction(int rating, string? feedback, string updatedBy)
        {
            SatisfactionRating = Math.Clamp(rating, 1, 5);
            SatisfactionFeedback = feedback;
            MarkAsUpdated(updatedBy);
        }
    }
}
