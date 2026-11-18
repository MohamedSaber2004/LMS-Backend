namespace LMS.Application.Features.Onboarding.DTOs
{
    public class InstructorReviewDto
    {
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
        public string LearnerFirstName { get; set; } = string.Empty;
        public string? LearnerCountryCode { get; set; }
    }
}
