using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class LearnerDevicePolicy : BaseEntity<Guid>
    {
        public const int DefaultInactivityDays = 30;
        public const int MaxInactivityDays = 365;

        public int InactivityDays { get; private set; } = DefaultInactivityDays;

        public static LearnerDevicePolicy Create(int inactivityDays) => new()
        {
            InactivityDays = inactivityDays
        };

        public void Update(int inactivityDays) => InactivityDays = inactivityDays;
    }
}
