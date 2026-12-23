using LMS.Application.Features.AboutUs.DTOs;
using LMS.Application.Features.Articles.DTOs;
using LMS.Application.Features.Onboarding.DTOs;
using LMS.Application.Features.Packages.DTOs;
using LMS.Application.Features.Subscriptions.DTOs;

namespace LMS.Application.Features.LandingPage.DTOs
{
    public class LandingPageDto
    {
        public LandingPageSectionDto<HeroDto?> Hero { get; set; } = new();
        public LandingPageSectionDto<AboutUsDetailsDto?> AboutUs { get; set; } = new();
        public LandingPageSectionDto<List<StatisticDto>> Statistics { get; set; } = new() { Data = new() };
        public LandingPageSectionDto<List<FeatureDto>> Features { get; set; } = new() { Data = new() };
        public LandingPageSectionDto<List<HowItWorksStepDto>> HowItWorks { get; set; } = new() { Data = new() };
        public LandingPageSectionDto<List<TestimonialDto>> Testimonials { get; set; } = new() { Data = new() };
        public LandingPageSectionDto<List<FaqDto>> Faqs { get; set; } = new() { Data = new() };
        public LandingPageSectionDto<List<FeaturedCourseDto>> FeaturedCourses { get; set; } = new() { Data = new() };
        public LandingPageSectionDto<List<FeaturedInstructorDto>> FeaturedInstructors { get; set; } = new() { Data = new() };
        public LandingPageSectionDto<List<ArticleListItemDto>> Articles { get; set; } = new() { Data = new() };
        public LandingPageSectionDto<List<SubscriptionPlanDto>> SubscriptionPlans { get; set; } = new() { Data = new() };
        public LandingPageSectionDto<List<PackageCatalogItemDto>> SessionPackages { get; set; } = new() { Data = new() };
        public LandingPageSectionDto<FooterDto?> Footer { get; set; } = new();
    }

    public class LandingPageSectionDto<T>
    {
        public T Data { get; set; } = default!;
        public int DisplayOrder { get; set; }
        public bool IsVisible { get; set; }
    }

    public class HeroDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }

    public class StatisticDto
    {
        public Guid Id { get; set; }
        public string Label { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public int DisplayOrder { get; set; }
    }

    public class FeatureDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public int DisplayOrder { get; set; }
    }

    public class HowItWorksStepDto
    {
        public Guid Id { get; set; }
        public int StepNumber { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public int DisplayOrder { get; set; }
    }

    public class TestimonialDto
    {
        public Guid Id { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public string? AuthorRole { get; set; }
        public string? AuthorImageUrl { get; set; }
        public string Content { get; set; } = string.Empty;
        public int Rating { get; set; }
        public int DisplayOrder { get; set; }
    }

    public class FaqDto
    {
        public Guid Id { get; set; }
        public string Question { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
        public int Order { get; set; }
    }

    public class FeaturedCourseDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? CoverUrl { get; set; }
        public decimal Price { get; set; }
        public string Level { get; set; } = string.Empty;
    }

    public class FeaturedInstructorDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;
        public int YearsOfExperience { get; set; }
        public string Education { get; set; } = string.Empty;
        public string? LinkedInUrl { get; set; }
        public decimal HourlyRate { get; set; }
        public decimal Session25MinPrice { get; set; }
        public decimal Session50MinPrice { get; set; }
        public string? CountryName { get; set; }
        public string? CountryCode { get; set; }
        public string? ProfileImageUrl { get; set; }
        public string? IntroVideoPath { get; set; }
        public IReadOnlyCollection<InstructorCertificateItemDto> Certificates { get; set; } = Array.Empty<InstructorCertificateItemDto>();
        public DateTime ApprovedAt { get; set; }
        public bool IsNativeSpeaker { get; set; }
        public IReadOnlyCollection<string> Languages { get; set; } = Array.Empty<string>();
        public decimal RatingAverage { get; set; }
        public int TotalReviews { get; set; }
        public int CompletedSessionsCount { get; set; }
        public IReadOnlyCollection<InstructorAvailabilitySlotItemDto> AvailabilitySlots { get; set; } = Array.Empty<InstructorAvailabilitySlotItemDto>();
    }

    public class FooterHyperLinkDto
    {
        public string Title { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
    }

    public class FooterDto
    {
        public Guid Id { get; set; }
        public string? TwitterUrl { get; set; }
        public string? SnapchatUrl { get; set; }
        public string? TikTokUrl { get; set; }
        public string? YouTubeUrl { get; set; }
        public string? InstagramUrl { get; set; }
        public string? FacebookUrl { get; set; }
        public string? CopyrightText { get; set; }
        public List<FooterHyperLinkDto> HyperLinks { get; set; } = new();
    }

    public class SectionOrderDto
    {
        public string SectionKey { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
        public bool IsVisible { get; set; }
    }
}
