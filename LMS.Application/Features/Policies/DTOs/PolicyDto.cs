using LMS.Domain.Enums;

namespace LMS.Application.Features.Policies.DTOs
{
    public class PolicySectionDto
    {
        public string Title { get; set; } = string.Empty;

        public string Body { get; set; } = string.Empty;
    }

    public class PolicyDto
    {
        public PolicyType Type { get; set; }

        public string Title { get; set; } = string.Empty;

        public DateTime LastUpdatedAtUtc { get; set; }

        public IReadOnlyCollection<PolicySectionDto> Sections { get; set; } = Array.Empty<PolicySectionDto>();
    }
}
