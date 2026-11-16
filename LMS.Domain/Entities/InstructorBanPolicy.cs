using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class InstructorBanPolicy : BaseEntity<Guid>
    {
        public const int DefaultDurationHours = 48;
        public const int MaxDurationHours = 8760;

        public bool AutoBanEnabled { get; private set; } = true;

        public int DurationHours { get; private set; } = DefaultDurationHours;

        public static InstructorBanPolicy Create(bool autoBanEnabled, int durationHours)
        {
            return new InstructorBanPolicy
            {
                AutoBanEnabled = autoBanEnabled,
                DurationHours = durationHours
            };
        }

        public void Update(bool autoBanEnabled, int durationHours)
        {
            AutoBanEnabled = autoBanEnabled;
            DurationHours = durationHours;
        }
    }
}
