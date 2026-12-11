using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class Article : BaseEntity<Guid>
    {
        public string Title { get; private set; } = string.Empty;
        public string Summary { get; private set; } = string.Empty;
        public string Content { get; private set; } = string.Empty;
        public string? CoverImageUrl { get; private set; }
        public string? AuthorName { get; private set; }
        public Guid CategoryId { get; private set; }
        public ArticleCategory Category { get; private set; } = null!;
        public bool IsPublished { get; private set; }
        public DateTime? PublishedAt { get; private set; }

        // SEO Metadata
        public string? MetaTitle { get; private set; }
        public string? MetaDescription { get; private set; }
        public List<string> MetaKeywords { get; private set; } = new();

        public static Article Create(
            string title,
            string summary,
            string content,
            string? coverImageUrl,
            string? authorName,
            Guid categoryId,
            bool isPublished,
            string? metaTitle,
            string? metaDescription,
            IEnumerable<string>? metaKeywords)
        {
            return new Article
            {
                Title = title,
                Summary = summary,
                Content = content,
                CoverImageUrl = coverImageUrl,
                AuthorName = authorName,
                CategoryId = categoryId,
                IsPublished = isPublished,
                PublishedAt = isPublished ? DateTime.UtcNow : null,
                MetaTitle = metaTitle,
                MetaDescription = metaDescription,
                MetaKeywords = metaKeywords?.ToList() ?? new List<string>()
            };
        }

        public void Update(
            string title,
            string summary,
            string content,
            string? coverImageUrl,
            string? authorName,
            Guid categoryId,
            bool isPublished,
            string? metaTitle,
            string? metaDescription,
            IEnumerable<string>? metaKeywords)
        {
            Title = title;
            Summary = summary;
            Content = content;
            CoverImageUrl = coverImageUrl;
            AuthorName = authorName;
            CategoryId = categoryId;
            if (isPublished && !IsPublished)
                PublishedAt = DateTime.UtcNow;
            else if (!isPublished)
                PublishedAt = null;
            IsPublished = isPublished;
            MetaTitle = metaTitle;
            MetaDescription = metaDescription;
            MetaKeywords = metaKeywords?.ToList() ?? new List<string>();
        }
    }
}
