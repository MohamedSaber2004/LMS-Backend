using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class TrialPeriod : BaseEntity<Guid>
    {
        public string Name { get; private set; } = string.Empty;

        public DateTime StartsAtUtc { get; private set; }

        public DateTime EndsAtUtc { get; private set; }

        public int SessionsPerLearner { get; private set; }

        public static TrialPeriod Create(
            string name,
            DateTime startsAtUtc,
            DateTime endsAtUtc,
            int sessionsPerLearner)
        {
            return new TrialPeriod
            {
                Name = name,
                StartsAtUtc = startsAtUtc,
                EndsAtUtc = endsAtUtc,
                SessionsPerLearner = sessionsPerLearner
            };
        }

        public void Update(
            string name,
            DateTime startsAtUtc,
            DateTime endsAtUtc,
            int sessionsPerLearner)
        {
            Name = name;
            StartsAtUtc = startsAtUtc;
            EndsAtUtc = endsAtUtc;
            SessionsPerLearner = sessionsPerLearner;
        }

        public bool Covers(DateTime instantUtc)
            => IsActive && StartsAtUtc <= instantUtc && EndsAtUtc > instantUtc;
    }
}
