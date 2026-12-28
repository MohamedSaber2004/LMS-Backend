using LMS.Domain.Common;
using LMS.Domain.Enums;

namespace LMS.Domain.Entities
{
    public class PackageCreditTransaction : BaseEntity<Guid>
    {
        public Guid LearnerPackageId { get; private set; }
        public virtual LearnerPackage LearnerPackage { get; private set; } = null!;

        public Guid LearnerId { get; private set; }
        public virtual Learner Learner { get; private set; } = null!;

        public Guid? SessionId { get; private set; }
        public Guid? SessionBookingId { get; private set; }

        public CreditTransactionType Type { get; private set; }
        public int SessionsDelta { get; private set; }
        public decimal HoursDelta { get; private set; }
        public decimal MonetaryAmountSnapshot { get; private set; }
        public int BalanceAfterSessions { get; private set; }
        public string Description { get; private set; } = null!;
        public DateTime OccurredAtUtc { get; private set; }

        public static PackageCreditTransaction Create(
            Guid learnerPackageId,
            Guid learnerId,
            CreditTransactionType type,
            int sessionsDelta,
            int balanceAfterSessions,
            decimal monetaryAmountSnapshot,
            string description,
            Guid? sessionId = null,
            Guid? sessionBookingId = null,
            DateTime? occurredAtUtc = null)
        {
            return new PackageCreditTransaction
            {
                LearnerPackageId = learnerPackageId,
                LearnerId = learnerId,
                Type = type,
                SessionsDelta = sessionsDelta,
                HoursDelta = sessionsDelta * 0.5m,
                MonetaryAmountSnapshot = monetaryAmountSnapshot,
                BalanceAfterSessions = balanceAfterSessions,
                Description = description,
                SessionId = sessionId,
                SessionBookingId = sessionBookingId,
                OccurredAtUtc = occurredAtUtc ?? DateTime.UtcNow
            };
        }
    }
}
