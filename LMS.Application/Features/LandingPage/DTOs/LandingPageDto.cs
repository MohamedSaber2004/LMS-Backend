using LMS.Application.Features.AboutUs.DTOs;
using LMS.Application.Features.Articles.DTOs;
using LMS.Application.Features.Packages.DTOs;
using LMS.Application.Features.Subscriptions.DTOs;

namespace LMS.Application.Features.LandingPage.DTOs
{
    public class LandingPageDto
    {
        public HeroDto? Hero { get; set; }
        public AboutUsDetailsDto? AboutUs { get; set; }
        public List<StatisticDto> Statistics { get; set; } = new();
        public List<FeatureDto> Features { get; set; } = new();
        public List<HowItWorksStepDto> HowItWorks { get; set; } = new();
        public List<TestimonialDto> Testimonials { get; set; } = new();
        public List<FaqDto> Faqs { get; set; } = new();
        public List<FeaturedCourseDto> FeaturedCourses { get; set; } = new();
        public List<FeaturedInstructorDto> FeaturedInstructors { get; set; } = new();
        public List<ArticleListItemDto> Articles { get; set; } = new();
        public List<SubscriptionPlanDto> SubscriptionPlans { get; set; } = new();
        public List<PackageCatalogItemDto> SessionPackages { get; set; } = new();
        public FooterDto? Footer { get; set; }
        public List<SectionOrderDto> SectionOrder { get; set; } = new();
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
        public string FullName { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;
        public string? ProfileImageUrl { get; set; }
        public decimal RatingAverage { get; set; }
        public int TotalReviews { get; set; }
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
    }

    public class SectionOrderDto
    {
        public string SectionKey { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
        public bool IsVisible { get; set; }
    }
}
