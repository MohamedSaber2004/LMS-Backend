using LMS.Domain.Enums;

namespace LMS.Application.Features.InstructorProfile.DTOs
{
    public class AdminTeacherDetailsDto
    {
        public Guid InstructorId { get; set; }
        public Guid UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public string? Country { get; set; }
        public string Specialization { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;
        public int YearsOfExperience { get; set; }
        public string Education { get; set; } = string.Empty;
        public string? LinkedInUrl { get; set; }
        public decimal HourlyRate { get; set; }
        public decimal CommissionRate { get; set; }
        public bool IsNativeSpeaker { get; set; }
        public IReadOnlyCollection<string> Languages { get; set; } = Array.Empty<string>();
        public int? Rank { get; set; }
        public decimal RatingAverage { get; set; }
        public int TotalReviews { get; set; }
        public int CompletedSessionsCount { get; set; }
        public bool VacationMode { get; set; }
        public bool IsActive { get; set; }
        public bool IsBanned { get; set; }
        public DateTime? BannedAt { get; set; }
        public string? BanReason { get; set; }
        public DateTime? BannedUntil { get; set; }
        public DateTime JoinedAtUtc { get; set; }
        public InstructorApplicationStatus? ApplicationStatus { get; set; }
        public DateTime? ApplicationReviewedAtUtc { get; set; }
        public string? ApplicationReviewNotes { get; set; }
        public string? IntroVideoPath { get; set; }
        public IReadOnlyCollection<string> CertificatePaths { get; set; } = Array.Empty<string>();
        public IReadOnlyCollection<AdminTeacherReviewDto> Reviews { get; set; } = Array.Empty<AdminTeacherReviewDto>();
    }

    public class AdminTeacherReviewDto
    {
        public Guid Id { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
        public string LearnerFirstName { get; set; } = string.Empty;
        public string? LearnerCountryCode { get; set; }
    }
}
