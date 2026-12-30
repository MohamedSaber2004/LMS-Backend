using LMS.Domain.Enums;

namespace LMS.Application.Features.Wallet.DTOs
{
    public class WithdrawalRequestDto
    {
        public Guid Id { get; set; }
        public Guid InstructorId { get; set; }
        public Guid WalletId { get; set; }
        public Guid PayoutMethodId { get; set; }
        public string? PayoutMethodName { get; set; }
        public string AccountDetails { get; set; } = null!;
        public decimal RequestedAmount { get; set; }
        public decimal FeeAmount { get; set; }
        public decimal NetAmount { get; set; }
        public WithdrawalRequestStatus Status { get; set; }
        public string? Note { get; set; }
        public string? ReferenceNumber { get; set; }
        public string? FailureOrRejectionReason { get; set; }
        public Guid? ReviewedByUserId { get; set; }
        public DateTime? ExecutedAtUtc { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
