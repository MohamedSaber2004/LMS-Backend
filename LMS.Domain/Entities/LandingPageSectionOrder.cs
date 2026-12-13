using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class LandingPageSectionOrder : BaseEntity<Guid>
    {
        public string SectionKey { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
        public bool IsVisible { get; set; } = true;
    }
}
