namespace LMS.Application.Features.LearnerProfile.DTOs
{
    public class LearnerInstructorStatsDto
    {
        public int CompletedSessionsCount { get; set; }
        public int TotalMinutes { get; set; }
        public DateTime? FirstSessionAtUtc { get; set; }
        public DateTime? LastSessionAtUtc { get; set; }
        public int MyReviewsCount { get; set; }
        public decimal MyAverageRating { get; set; }
        public int RatingsFromInstructorCount { get; set; }
        public decimal AverageRatingFromInstructor { get; set; }
    }
}
