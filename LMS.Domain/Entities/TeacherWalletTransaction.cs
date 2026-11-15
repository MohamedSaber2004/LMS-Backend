using LMS.Domain.Common;
using LMS.Domain.Enums;

namespace LMS.Domain.Entities
{
    public class TeacherWalletTransaction : BaseEntity<Guid>
    {
        public Guid WalletId { get; private set; }
        public virtual TeacherWallet Wallet { get; private set; } = null!;

        public Guid? SessionId { get; private set; }
        public virtual Session? Session { get; private set; }

        public Guid? SessionBookingId { get; private set; }
        public virtual SessionBooking? SessionBooking { get; private set; }

        public decimal Amount { get; private set; }
        public decimal GrossAmount { get; private set; }
        public decimal CommissionAmount { get; private set; }
        public decimal CommissionRate { get; private set; }
        public WalletTransactionType Type { get; private set; } = WalletTransactionType.SessionEarning;
        public WalletTransactionStatus Status { get; private set; }
        public string Description { get; private set; } = null!;

        public static TeacherWalletTransaction Create(
            Guid walletId,
            Guid? sessionId,
            Guid? sessionBookingId,
            decimal amount,
            decimal grossAmount,
            decimal commissionAmount,
            decimal commissionRate,
            WalletTransactionType type,
            WalletTransactionStatus status,
            string description)
        {
            return new TeacherWalletTransaction
            {
                WalletId = walletId,
                SessionId = sessionId,
                SessionBookingId = sessionBookingId,
                Amount = amount,
                GrossAmount = grossAmount,
                CommissionAmount = commissionAmount,
                CommissionRate = commissionRate,
                Type = type,
                Status = status,
                Description = description
            };
        }

        public void MarkReleased() => Status = WalletTransactionStatus.Released;

        public void MarkReversed() => Status = WalletTransactionStatus.Reversed;
    }
}
