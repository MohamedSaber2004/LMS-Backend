using LMS.Domain.Common;
using LMS.Domain.Enums;

namespace LMS.Domain.Entities
{
    public class RefundRequest : BaseEntity<Guid>
    {
        public Guid LearnerId { get; private set; }
        public virtual Learner Learner { get; private set; } = null!;

        public Guid LearnerPackageId { get; private set; }
        public virtual LearnerPackage LearnerPackage { get; private set; } = null!;

        public decimal RequestedAmount { get; private set; }
        public decimal? ApprovedAmount { get; private set; }
        public RefundRequestStatus Status { get; private set; }
        public RefundEligibilityType EligibilityType { get; private set; }
        public string LearnerReason { get; private set; } = null!;
        public string? RefundTransactionReference { get; private set; }
        public string? AdminDecisionNotes { get; private set; }
        public Guid? ReviewedByUserId { get; private set; }
        public DateTime? ReviewedAtUtc { get; private set; }

        public static RefundRequest Create(
            Guid learnerId,
            Guid learnerPackageId,
            decimal requestedAmount,
            RefundEligibilityType eligibilityType,
            string learnerReason)
        {
            return new RefundRequest
            {
                LearnerId = learnerId,
                LearnerPackageId = learnerPackageId,
                RequestedAmount = requestedAmount,
                Status = RefundRequestStatus.PendingReview,
                EligibilityType = eligibilityType,
                LearnerReason = learnerReason.Trim()
            };
        }

        public void Approve(
            decimal approvedAmount,
            string refundTransactionReference,
            Guid reviewedByUserId,
            string? adminDecisionNotes = null,
            DateTime? reviewedAtUtc = null)
        {
            if (Status != RefundRequestStatus.PendingReview)
            {
                throw new InvalidOperationException("Only pending refund requests can be approved.");
            }

            if (approvedAmount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(approvedAmount), "Approved amount must be greater than zero.");
            }

            if (string.IsNullOrWhiteSpace(refundTransactionReference))
            {
                throw new ArgumentException("Refund transaction reference is required.", nameof(refundTransactionReference));
            }

            ApprovedAmount = approvedAmount;
            RefundTransactionReference = refundTransactionReference.Trim();
            AdminDecisionNotes = string.IsNullOrWhiteSpace(adminDecisionNotes) ? null : adminDecisionNotes.Trim();
            ReviewedByUserId = reviewedByUserId;
            ReviewedAtUtc = reviewedAtUtc ?? DateTime.UtcNow;
            Status = RefundRequestStatus.Approved;
        }

        public void Reject(
            Guid reviewedByUserId,
            string adminDecisionNotes,
            DateTime? reviewedAtUtc = null)
        {
            if (Status != RefundRequestStatus.PendingReview)
            {
                throw new InvalidOperationException("Only pending refund requests can be rejected.");
            }

            if (string.IsNullOrWhiteSpace(adminDecisionNotes))
            {
                throw new ArgumentException("Decision notes are required when rejecting a refund request.", nameof(adminDecisionNotes));
            }

            AdminDecisionNotes = adminDecisionNotes.Trim();
            ReviewedByUserId = reviewedByUserId;
            ReviewedAtUtc = reviewedAtUtc ?? DateTime.UtcNow;
            Status = RefundRequestStatus.Rejected;
        }
    }
}
