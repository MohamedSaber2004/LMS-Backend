using LMS.Application.Features.Onboarding.DTOs;

namespace LMS.Application.Features.InstructorProfile.DTOs
{
    public class TeacherLearnerProfileDto
    {
        public Guid LearnerId { get; set; }
        public Guid UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public string? Country { get; set; }
        public decimal TotalHoursPurchased { get; set; }
        public decimal RemainingHours { get; set; }
        public int TotalSessionsCount { get; set; }
        public int CompletedSessionsCount { get; set; }
        public DateTime? LastSessionDate { get; set; }
        public DateTime? OnboardingSubmittedAt { get; set; }
        public IReadOnlyCollection<OnboardingAnswerGroupDto> OnboardingAnswerGroups { get; set; } = Array.Empty<OnboardingAnswerGroupDto>();
    }
}
