namespace LMS.Application.Features.Onboarding.DTOs
{
    public class InstructorOnboardingStatusDto
    {
        public bool OnboardingRequired { get; set; }
        public bool OnboardingCompleted { get; set; }
        public int TotalQuestions { get; set; }
        public int AnsweredQuestions { get; set; }
        public IReadOnlyCollection<Guid> PendingQuestionIds { get; set; } = Array.Empty<Guid>();
    }
}
