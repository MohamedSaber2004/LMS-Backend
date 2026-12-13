using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class LandingPageFeature : BaseEntity<Guid>
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public int DisplayOrder { get; set; }
    }
}
