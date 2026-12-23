using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class FooterHyperLink
    {
        public string Title { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
    }

    public class LandingPageFooter : BaseEntity<Guid>
    {
        public string? TwitterUrl { get; set; }
        public string? SnapchatUrl { get; set; }
        public string? TikTokUrl { get; set; }
        public string? YouTubeUrl { get; set; }
        public string? InstagramUrl { get; set; }
        public string? FacebookUrl { get; set; }
        public string? CopyrightText { get; set; }
        public List<FooterHyperLink> HyperLinks { get; set; } = new();
    }
}
