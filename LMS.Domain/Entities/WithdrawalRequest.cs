using LMS.Domain.Common;
using LMS.Domain.Enums;

namespace LMS.Domain.Entities
{
    public class WithdrawalRequest : BaseEntity<Guid>
    {
        public Guid InstructorId { get; private set; }
        public virtual Instructor Instructor { get; private set; } = null!;

        public Guid WalletId { get; private set; }
        public virtual TeacherWallet Wallet { get; private set; } = null!;

        public Guid PayoutMethodId { get; private set; }
        public virtual PayoutMethod PayoutMethod { get; private set; } = null!;

        public string AccountDetails { get; private set; } = null!;
        public decimal RequestedAmount { get; private set; }
        public decimal FeeAmount { get; private set; }
        public decimal NetAmount { get; private set; }
        public WithdrawalRequestStatus Status { get; private set; }
        public string? Note { get; private set; }

        // Finance execution details
        public string? ReferenceNumber { get; private set; }
        public string? FailureOrRejectionReason { get; private set; }
        public Guid? ReviewedByUserId { get; private set; }
        public DateTime? ExecutedAtUtc { get; private set; }

        public static WithdrawalRequest Create(
            Guid instructorId,
            Guid walletId,
            Guid payoutMethodId,
            string accountDetails,
            decimal requestedAmount,
            decimal feeAmount,
            string? note = null)
        {
            return new WithdrawalRequest
            {
                InstructorId = instructorId,
                WalletId = walletId,
                PayoutMethodId = payoutMethodId,
                AccountDetails = accountDetails.Trim(),
                RequestedAmount = requestedAmount,
                FeeAmount = feeAmount,
                NetAmount = requestedAmount - feeAmount,
                Status = WithdrawalRequestStatus.Pending,
                Note = note?.Trim()
            };
        }

        public void MarkUnderReview(Guid reviewedByUserId)
        {
            Status = WithdrawalRequestStatus.UnderReview;
            ReviewedByUserId = reviewedByUserId;
        }

        public void MarkCompleted(
            Guid reviewedByUserId,
            string referenceNumber,
            decimal? actualFeeAmount = null,
            DateTime? executedAtUtc = null)
        {
            if (actualFeeAmount.HasValue)
            {
                FeeAmount = actualFeeAmount.Value;
                NetAmount = RequestedAmount - FeeAmount;
            }

            Status = WithdrawalRequestStatus.Completed;
            ReviewedByUserId = reviewedByUserId;
            ReferenceNumber = referenceNumber.Trim();
            ExecutedAtUtc = executedAtUtc ?? AppNow;
        }

        public void MarkRejected(Guid reviewedByUserId, string reason)
        {
            Status = WithdrawalRequestStatus.Rejected;
            ReviewedByUserId = reviewedByUserId;
            FailureOrRejectionReason = reason.Trim();
            ExecutedAtUtc = AppNow;
        }

        public void MarkFailed(Guid reviewedByUserId, string reason)
        {
            Status = WithdrawalRequestStatus.Failed;
            ReviewedByUserId = reviewedByUserId;
            FailureOrRejectionReason = reason.Trim();
            ExecutedAtUtc = AppNow;
        }
    }
}
