using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class LandingPageStatistic : BaseEntity<Guid>
    {
        public string Label { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public int DisplayOrder { get; set; }
    }
}
