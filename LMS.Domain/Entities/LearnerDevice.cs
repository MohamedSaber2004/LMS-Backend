using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class LearnerDevice : BaseEntity<Guid>
    {
        public Guid LearnerId { get; private set; }
        public string DeviceKey { get; private set; } = null!;
        public string? DeviceName { get; private set; }
        public string? DeviceType { get; private set; }
        public bool IsMobile { get; private set; }
        public DateTime FirstSeenAt { get; private set; }
        public DateTime LastSeenAt { get; private set; }

        public virtual Learner Learner { get; private set; } = null!;

        public static LearnerDevice Create(
            Guid learnerId,
            string deviceKey,
            DateTime nowUtc,
            string? deviceName = null,
            string? deviceType = null,
            bool isMobile = false) => new()
        {
            LearnerId = learnerId,
            DeviceKey = deviceKey,
            DeviceName = deviceName,
            DeviceType = deviceType,
            IsMobile = isMobile,
            FirstSeenAt = nowUtc,
            LastSeenAt = nowUtc
        };

        public void MarkSeen(DateTime nowUtc, string? deviceName = null, string? deviceType = null, bool? isMobile = null)
        {
            LastSeenAt = nowUtc;
            if (!string.IsNullOrWhiteSpace(deviceName))
            {
                DeviceName = deviceName;
            }
            if (!string.IsNullOrWhiteSpace(deviceType))
            {
                DeviceType = deviceType;
            }
            if (isMobile.HasValue)
            {
                IsMobile = isMobile.Value;
            }
        }
    }
}
