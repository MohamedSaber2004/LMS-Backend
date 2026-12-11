using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class AboutUs : BaseEntity<Guid>
    {
        public string Title { get; private set; } = string.Empty;
        public string ShortDescription { get; private set; } = string.Empty;
        public string Content { get; private set; } = string.Empty;
        public string? Vision { get; private set; }
        public string? Mission { get; private set; }
        public string? ImageUrl { get; private set; }

        // SEO Metadata
        public string? MetaTitle { get; private set; }
        public string? MetaDescription { get; private set; }
        public List<string> MetaKeywords { get; private set; } = new();
        public string? OgImageUrl { get; private set; }

        public static AboutUs Create(
            string title,
            string shortDescription,
            string content,
            string? vision,
            string? mission,
            string? imageUrl,
            string? metaTitle,
            string? metaDescription,
            IEnumerable<string>? metaKeywords,
            string? ogImageUrl)
        {
            return new AboutUs
            {
                Title = title,
                ShortDescription = shortDescription,
                Content = content,
                Vision = vision,
                Mission = mission,
                ImageUrl = imageUrl,
                MetaTitle = metaTitle,
                MetaDescription = metaDescription,
                MetaKeywords = metaKeywords?.ToList() ?? new List<string>(),
                OgImageUrl = ogImageUrl
            };
        }

        public void Update(
            string title,
            string shortDescription,
            string content,
            string? vision,
            string? mission,
            string? imageUrl,
            string? metaTitle,
            string? metaDescription,
            IEnumerable<string>? metaKeywords,
            string? ogImageUrl)
        {
            Title = title;
            ShortDescription = shortDescription;
            Content = content;
            Vision = vision;
            Mission = mission;
            ImageUrl = imageUrl;
            MetaTitle = metaTitle;
            MetaDescription = metaDescription;
            MetaKeywords = metaKeywords?.ToList() ?? new List<string>();
            OgImageUrl = ogImageUrl;
        }
    }
}
