namespace LMS.Application.Features.TrialPeriods.DTOs
{
    public class TrialPeriodDto
    {
        public TrialPeriodDto() { }

        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime StartsAtUtc { get; set; }
        public DateTime EndsAtUtc { get; set; }
        public int SessionsPerLearner { get; set; }
        public bool IsActive { get; set; }
        public bool IsCurrent { get; set; }
    }
}
