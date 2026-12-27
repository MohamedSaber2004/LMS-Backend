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

        private const int MinutesPerSession = 30;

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
                TotalPrice = totalPrice ?? totalHours * hourlyRateSnapshot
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
                TotalPrice = totalPrice ?? totalHours * hourlyRateSnapshot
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

        public void AddSessions(int sessions)
        {
            TotalSessions += sessions;
            RemainingSessions += sessions;
            TotalHours = ToHours(TotalSessions);
            RemainingHours = ToHours(RemainingSessions);
            Active();
        }

        private static decimal ToHours(int sessions) => sessions * MinutesPerSession / 60m;
    }
}
