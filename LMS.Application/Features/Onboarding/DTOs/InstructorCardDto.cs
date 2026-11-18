namespace LMS.Application.Features.Onboarding.DTOs
{
    public class InstructorCardDto
    {
        public InstructorCardDto() { }

        public InstructorCardDto(
            Guid id,
            Guid userId,
            string fullName,
            string specialization,
            string bio,
            int yearsOfExperience,
            string education,
            string? linkedInUrl,
            decimal hourlyRate,
            string? countryName,
            string? introVideoPath,
            IReadOnlyCollection<InstructorCertificateItemDto> certificates,
            DateTime approvedAt,
            bool isNativeSpeaker = true,
            IReadOnlyCollection<string>? languages = null,
            decimal ratingAverage = 0.0m,
            int totalReviews = 0,
            int completedSessionsCount = 0,
            string? profilePictureUrl = null,
            string? countryCode = null,
            int totalStudentsCount = 0,
            bool isWishlisted = false,
            decimal session30MinPrice = 0.0m,
            decimal session60MinPrice = 0.0m,
            bool hasFreeTrialAvailable = false)
        {
            Id = id;
            UserId = userId;
            FullName = fullName;
            Specialization = specialization;
            Bio = bio;
            YearsOfExperience = yearsOfExperience;
            Education = education;
            LinkedInUrl = linkedInUrl;
            HourlyRate = hourlyRate;
            CountryName = countryName;
            CountryCode = countryCode;
            ProfilePictureUrl = profilePictureUrl;
            IntroVideoPath = introVideoPath;
            Certificates = certificates;
            ApprovedAt = approvedAt;
            IsNativeSpeaker = isNativeSpeaker;
            Languages = languages ?? Array.Empty<string>();
            RatingAverage = ratingAverage;
            TotalReviews = totalReviews;
            CompletedSessionsCount = completedSessionsCount;
            TotalStudentsCount = totalStudentsCount;
            IsWishlisted = isWishlisted;
            Session30MinPrice = session30MinPrice;
            Session60MinPrice = session60MinPrice;
            HasFreeTrialAvailable = hasFreeTrialAvailable;
        }

        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? ProfilePictureUrl { get; set; }
        public string Specialization { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;
        public int YearsOfExperience { get; set; }
        public string Education { get; set; } = string.Empty;
        public string? LinkedInUrl { get; set; }
        public decimal HourlyRate { get; set; }
        public decimal Session30MinPrice { get; set; }
        public decimal Session60MinPrice { get; set; }
        public string? CountryName { get; set; }
        public string? CountryCode { get; set; }
        public string? IntroVideoPath { get; set; }
        public IReadOnlyCollection<InstructorCertificateItemDto> Certificates { get; set; } = Array.Empty<InstructorCertificateItemDto>();
        public DateTime ApprovedAt { get; set; }
        public bool IsNativeSpeaker { get; set; }
        public IReadOnlyCollection<string> Languages { get; set; } = Array.Empty<string>();
        public decimal RatingAverage { get; set; }
        public int TotalReviews { get; set; }
        public int CompletedSessionsCount { get; set; }
        public int TotalStudentsCount { get; set; }
        public bool IsWishlisted { get; set; }
        public bool HasFreeTrialAvailable { get; set; }
    }
}
