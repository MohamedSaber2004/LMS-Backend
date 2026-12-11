namespace LMS.Application.Features.AboutUs.DTOs
{
    public class AboutUsSummaryDto
    {
        public string Title { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
    }

    public class AboutUsDetailsDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string? Vision { get; set; }
        public string? Mission { get; set; }
        public string? ImageUrl { get; set; }
        public string? MetaTitle { get; set; }
        public string? MetaDescription { get; set; }
        public List<string> MetaKeywords { get; set; } = new();
        public string? OgImageUrl { get; set; }
    }
}
