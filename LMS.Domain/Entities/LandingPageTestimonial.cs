using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class LandingPageTestimonial : BaseEntity<Guid>
    {
        public Guid? LearnerId { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public string? AuthorRole { get; set; }
        public string? AuthorImageUrl { get; set; }
        public string Content { get; set; } = string.Empty;
        public int Rating { get; set; } = 5;
        public int DisplayOrder { get; set; }
        public bool IsApproved { get; set; } = true;
    }
}
