using LMS.Domain.Enums;

namespace LMS.Application.Features.Subscriptions.DTOs
{
    public class LearnerSubscriptionDto
    {
        public Guid Id { get; set; }
        public Guid PlanId { get; set; }
        public string PlanName { get; set; } = string.Empty;
        public Guid? CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public DateTime StartsAtUtc { get; set; }
        public DateTime EndsAtUtc { get; set; }
        public SubscriptionStatus Status { get; set; }
        public bool IsActiveNow { get; set; }
        public bool IncludesBooks { get; set; }
        public bool IncludesQuizzes { get; set; }
        public bool IncludesAiAgent { get; set; }
        public int DeviceLimit { get; set; }
    }
}
