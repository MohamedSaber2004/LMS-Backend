using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class LandingPageHowItWorksStep : BaseEntity<Guid>
    {
        public int StepNumber { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public int DisplayOrder { get; set; }
    }
}
