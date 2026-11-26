namespace LMS.Application.Features.Onboarding.DTOs
{
    public class LearnerOnboardingSummaryDto
    {
        public Guid UserId { get; set; }
        public Guid? LearnerId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public DateTime? LastSubmittedAt { get; set; }
        public int TotalQuestionsAnswered { get; set; }
        public IReadOnlyCollection<OnboardingAnswerGroupDto> AnswerGroups { get; set; } = Array.Empty<OnboardingAnswerGroupDto>();
    }
}
