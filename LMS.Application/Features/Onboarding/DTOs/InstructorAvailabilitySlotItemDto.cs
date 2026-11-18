namespace LMS.Application.Features.Onboarding.DTOs
{
    public class InstructorAvailabilitySlotItemDto
    {
        public int Day { get; set; }
        public string DayName { get; set; } = string.Empty;
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
    }
}
