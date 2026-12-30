using LMS.Domain.Common;
using LMS.Domain.Enums;

namespace LMS.Domain.Entities
{
    public class TeacherWallet : BaseEntity<Guid>
    {
        public Guid InstructorId { get; private set; }
        public virtual Instructor Instructor { get; private set; } = null!;

        public decimal AvailableBalance { get; private set; }
        public decimal ReservedBalance { get; private set; }
        public decimal PendingBalance { get; private set; }
        public decimal TotalEarned { get; private set; }

        public virtual ICollection<TeacherWalletTransaction> Transactions { get; private set; } = new List<TeacherWalletTransaction>();

        public static TeacherWallet Create(Guid instructorId)
        {
            return new TeacherWallet
            {
                InstructorId = instructorId,
                AvailableBalance = 0m,
                ReservedBalance = 0m,
                PendingBalance = 0m,
                TotalEarned = 0m
            };
        }

        public TeacherWalletTransaction HoldSessionEarnings(
            Guid sessionId,
            Guid sessionBookingId,
            decimal grossAmount,
            decimal commissionRate,
            string? description = null)
        {
            var commissionAmount = grossAmount * (commissionRate / 100m);
            var netEarnings = grossAmount - commissionAmount;

            PendingBalance += netEarnings;

            var transaction = TeacherWalletTransaction.Create(
                Id,
                sessionId,
                sessionBookingId,
                netEarnings,
                grossAmount,
                commissionAmount,
                commissionRate,
                WalletTransactionType.SessionEarning,
                WalletTransactionStatus.Held,
                description ?? $"Held earnings for session {sessionId}");

            Transactions.Add(transaction);
            return transaction;
        }

        public void ReleaseSessionEarnings(Guid sessionId)
        {
            foreach (var held in HeldEarnings(earning => earning.SessionId == sessionId))
            {
                held.MarkReleased();
                PendingBalance = Math.Max(0m, PendingBalance - held.Amount);
                AvailableBalance += held.Amount;
                TotalEarned += held.Amount;
            }
        }

        public void ReverseSessionEarnings(Guid sessionId)
        {
            foreach (var held in HeldEarnings(earning => earning.SessionId == sessionId))
            {
                held.MarkReversed();
                PendingBalance = Math.Max(0m, PendingBalance - held.Amount);
            }
        }

        public void ReverseSeatEarnings(Guid sessionBookingId)
        {
            foreach (var held in HeldEarnings(earning => earning.SessionBookingId == sessionBookingId))
            {
                held.MarkReversed();
                PendingBalance = Math.Max(0m, PendingBalance - held.Amount);
            }
        }

        public TeacherWalletTransaction ReserveForWithdrawal(decimal amount, string? note = null)
        {
            if (amount <= 0)
                throw new InvalidOperationException("Withdrawal amount must be greater than zero.");
            if (amount > AvailableBalance)
                throw new InvalidOperationException("Withdrawal amount exceeds available balance.");

            AvailableBalance -= amount;
            ReservedBalance += amount;

            var transaction = TeacherWalletTransaction.Create(
                Id, null, null, -amount, amount, 0, 0,
                WalletTransactionType.PayoutWithdrawal,
                WalletTransactionStatus.Held,
                note ?? $"Reserved withdrawal request of {amount:N2}");

            Transactions.Add(transaction);
            return transaction;
        }

        public void ReleaseReservedWithdrawal(decimal amount, TeacherWalletTransaction transaction)
        {
            ReservedBalance = Math.Max(0m, ReservedBalance - amount);
            transaction.MarkReleased();
        }

        public void RefundReservedWithdrawal(decimal amount, TeacherWalletTransaction transaction)
        {
            ReservedBalance = Math.Max(0m, ReservedBalance - amount);
            AvailableBalance += amount;
            transaction.MarkReversed();
        }

        public TeacherWalletTransaction WithdrawEarnings(decimal amount, string? note = null)
        {
            if (amount <= 0)
            {
                throw new InvalidOperationException("Withdrawal amount must be greater than zero.");
            }

            if (amount > AvailableBalance)
            {
                throw new InvalidOperationException("Withdrawal amount exceeds available balance.");
            }

            AvailableBalance -= amount;

            var transaction = TeacherWalletTransaction.Create(
                Id,
                null,
                null,
                -amount,
                amount,
                0,
                0,
                WalletTransactionType.PayoutWithdrawal,
                WalletTransactionStatus.Released,
                note ?? $"Payout withdrawal request of {amount:N2}");

            Transactions.Add(transaction);
            return transaction;
        }

        private IReadOnlyList<TeacherWalletTransaction> HeldEarnings(Func<TeacherWalletTransaction, bool> match)
            => Transactions.Where(transaction => transaction.Type == WalletTransactionType.SessionEarning
                    && transaction.Status == WalletTransactionStatus.Held
                    && match(transaction))
                .ToList();
    }
}
