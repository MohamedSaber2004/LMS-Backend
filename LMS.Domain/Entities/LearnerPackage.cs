using LMS.Domain.Common;
using LMS.Domain.Enums;

namespace LMS.Domain.Entities
{
    public class LearnerPackage : BaseEntity<Guid>
    {
        public Guid LearnerId { get; private set; }
        public virtual Learner Learner { get; private set; } = null!;

        public Guid? InstructorId { get; private set; }
        public virtual Instructor? Instructor { get; private set; }

        public Guid? PackageTierId { get; private set; }
        public virtual PackageTier? PackageTier { get; private set; }

        public string PackageName { get; private set; } = null!;
        public SessionType Type { get; private set; }
        public decimal TotalHours { get; private set; }
        public decimal RemainingHours { get; private set; }
        public int TotalSessions { get; private set; }
        public int RemainingSessions { get; private set; }
        public decimal HourlyRateSnapshot { get; private set; }
        public decimal TotalPrice { get; private set; }
        public DateTime ExpiresAtUtc { get; private set; }
        public bool IsExpired { get; private set; }

        public bool AutoRenewEnabled { get; private set; }
        public DateTime? NextRenewalAtUtc { get; private set; }
        public decimal? NextRenewalAmountSnapshot { get; private set; }
        public DateTime? AutoRenewCancelledAtUtc { get; private set; }

        private const int MinutesPerSession = 30;
        public const int DefaultValidityDays = 30;
        public const int ExpiredPackageRefundGraceDays = 7;

        public static LearnerPackage Create(
            Guid learnerId,
            string packageName,
            decimal totalHours,
            SessionType type,
            decimal hourlyRateSnapshot = 0m,
            Guid? instructorId = null,
            decimal? totalPrice = null,
            Guid? packageTierId = null)
        {
            var totalSessions = (int)Math.Round(totalHours * 60m / MinutesPerSession);

            return new LearnerPackage
            {
                LearnerId = learnerId,
                InstructorId = instructorId,
                PackageTierId = packageTierId,
                PackageName = packageName,
                Type = type,
                TotalHours = totalHours,
                RemainingHours = totalHours,
                TotalSessions = totalSessions,
                RemainingSessions = totalSessions,
                HourlyRateSnapshot = hourlyRateSnapshot,
                TotalPrice = totalPrice ?? totalHours * hourlyRateSnapshot,
                ExpiresAtUtc = DateTime.UtcNow.AddDays(DefaultValidityDays),
                IsExpired = false,
                AutoRenewEnabled = false
            };
        }

        public static LearnerPackage Create(
            Guid learnerId,
            string packageName,
            int totalSessions,
            SessionType type,
            decimal hourlyRateSnapshot = 0m,
            Guid? instructorId = null,
            decimal? totalPrice = null,
            Guid? packageTierId = null)
        {
            var totalHours = ToHours(totalSessions);

            return new LearnerPackage
            {
                LearnerId = learnerId,
                InstructorId = instructorId,
                PackageTierId = packageTierId,
                PackageName = packageName,
                Type = type,
                TotalHours = totalHours,
                RemainingHours = totalHours,
                TotalSessions = totalSessions,
                RemainingSessions = totalSessions,
                HourlyRateSnapshot = hourlyRateSnapshot,
                TotalPrice = totalPrice ?? totalHours * hourlyRateSnapshot,
                ExpiresAtUtc = DateTime.UtcNow.AddDays(DefaultValidityDays),
                IsExpired = false,
                AutoRenewEnabled = false
            };
        }

        public void DeductSessions(int sessions)
        {
            RemainingSessions = Math.Max(0, RemainingSessions - sessions);
            RemainingHours = ToHours(RemainingSessions);

            if (RemainingSessions == 0)
            {
                Deactive();
            }
        }

        public void RefundSessions(int sessions)
        {
            RemainingSessions += sessions;
            RemainingHours = ToHours(RemainingSessions);
            Active();
        }

        public void RefundSessionsAfterExpiry(int sessions, DateTime nowUtc, int graceDays = ExpiredPackageRefundGraceDays)
        {
            RemainingSessions += sessions;
            RemainingHours = ToHours(RemainingSessions);
            IsExpired = false;
            ExpiresAtUtc = nowUtc.AddDays(graceDays);
            Active();
        }

        public void AddSessions(int sessions)
        {
            TotalSessions += sessions;
            RemainingSessions += sessions;
            TotalHours = ToHours(TotalSessions);
            RemainingHours = ToHours(RemainingSessions);
            Active();
        }

        public bool IsUsableAt(DateTime nowUtc)
            => IsActive && !IsExpired && ExpiresAtUtc > nowUtc && RemainingSessions > 0;

        public void EnableAutoRenew(decimal renewalAmount)
        {
            AutoRenewEnabled = true;
            NextRenewalAtUtc = ExpiresAtUtc;
            NextRenewalAmountSnapshot = renewalAmount;
            AutoRenewCancelledAtUtc = null;
        }

        public void DisableAutoRenew()
        {
            AutoRenewEnabled = false;
            NextRenewalAtUtc = null;
            AutoRenewCancelledAtUtc = DateTime.UtcNow;
        }

        public void MarkExpired()
        {
            IsExpired = true;
            RemainingSessions = 0;
            RemainingHours = 0m;
            Deactive();
        }

        private static decimal ToHours(int sessions) => sessions * MinutesPerSession / 60m;
    }
}
