using LMS.Domain.Enums;

namespace LMS.Application.Features.Refunds.DTOs
{
    public class RefundRequestDto
    {
        public Guid Id { get; set; }
        public Guid LearnerId { get; set; }
        public string? LearnerName { get; set; }
        public Guid LearnerPackageId { get; set; }
        public string? PackageName { get; set; }
        public int PackageTotalSessions { get; set; }
        public int PackageRemainingSessions { get; set; }
        public decimal PackageTotalPrice { get; set; }
        public decimal RequestedAmount { get; set; }
        public decimal? ApprovedAmount { get; set; }
        public RefundRequestStatus Status { get; set; }
        public RefundEligibilityType EligibilityType { get; set; }
        public string LearnerReason { get; set; } = string.Empty;
        public string? RefundTransactionReference { get; set; }
        public string? AdminDecisionNotes { get; set; }
        public Guid? ReviewedByUserId { get; set; }
        public DateTime? ReviewedAtUtc { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
