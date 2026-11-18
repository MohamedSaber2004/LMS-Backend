namespace LMS.Application.Features.LearnerProfile.DTOs
{
    public class MyReviewItemDto
    {
        public Guid Id { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }

        public Guid SessionId { get; set; }
        public string? SessionTitle { get; set; }
        public DateTime SessionStartsAtUtc { get; set; }
        public int SessionDurationMinutes { get; set; }

        public Guid InstructorId { get; set; }
        public string InstructorName { get; set; } = string.Empty;
        public string? InstructorProfilePictureUrl { get; set; }
    }
}
