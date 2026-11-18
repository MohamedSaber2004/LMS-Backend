using LMS.Domain.Enums;

namespace LMS.Application.Features.LearnerProfile.DTOs
{
    public class MySessionWithInstructorDto
    {
        public Guid SessionId { get; set; }
        public Guid BookingId { get; set; }
        public string? Title { get; set; }
        public SessionType Type { get; set; }
        public DateTime StartsAtUtc { get; set; }
        public DateTime EndsAtUtc { get; set; }
        public int DurationMinutes { get; set; }
        public SessionStatus Status { get; set; }
        public decimal Price { get; set; }
        public bool IsTrial { get; set; }
        public BookingStatus BookingStatus { get; set; }
        public bool IsReviewed { get; set; }
        public Guid? ReviewId { get; set; }
        public bool CanReview { get; set; }
    }
}
