namespace LMS.Application.Features.Onboarding.DTOs
{
    public class InstructorOnboardingSummaryDto
    {
        public Guid UserId { get; set; }
        public Guid InstructorId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public bool OnboardingCompleted { get; set; }
        public int TotalQuestions { get; set; }
        public int AnsweredQuestions { get; set; }
        public DateTime? LastSubmittedAt { get; set; }
        public IReadOnlyCollection<OnboardingAnswerGroupDto> AnswerGroups { get; set; } =
            Array.Empty<OnboardingAnswerGroupDto>();
    }
}
