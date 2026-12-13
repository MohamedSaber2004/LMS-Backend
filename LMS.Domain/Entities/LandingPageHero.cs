using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class LandingPageHero : BaseEntity<Guid>
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }
}
