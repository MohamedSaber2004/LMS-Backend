namespace LMS.Application.Features.LearnerProfile.DTOs
{
    public class LearnerInstructorSummaryDto
    {
        public Guid InstructorId { get; set; }
        public Guid UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? ProfilePictureUrl { get; set; }
        public string Specialization { get; set; } = string.Empty;
        public string? CountryName { get; set; }
        public string? CountryCode { get; set; }
        public bool IsNativeSpeaker { get; set; }
        public IReadOnlyCollection<string> Languages { get; set; } = Array.Empty<string>();
        public decimal HourlyRate { get; set; }
        public decimal Session25MinPrice { get; set; }
        public decimal Session50MinPrice { get; set; }
        public decimal RatingAverage { get; set; }
        public int TotalReviews { get; set; }
        public LearnerInstructorStatsDto Stats { get; set; } = new();
    }
}
