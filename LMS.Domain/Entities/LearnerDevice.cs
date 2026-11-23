using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class LearnerDevice : BaseEntity<Guid>
    {
        public Guid LearnerId { get; private set; }
        public string DeviceKey { get; private set; } = null!;
        public DateTime FirstSeenAt { get; private set; }
        public DateTime LastSeenAt { get; private set; }

        public virtual Learner Learner { get; private set; } = null!;

        public static LearnerDevice Create(Guid learnerId, string deviceKey, DateTime nowUtc) => new()
        {
            LearnerId = learnerId,
            DeviceKey = deviceKey,
            FirstSeenAt = nowUtc,
            LastSeenAt = nowUtc
        };

        public void MarkSeen(DateTime nowUtc) => LastSeenAt = nowUtc;
    }
}
