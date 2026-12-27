using LMS.Domain.Common;
using LMS.Domain.Enums;

namespace LMS.Domain.Entities
{
    public class Policy : BaseEntity<Guid>
    {
        public PolicyType Type { get; private set; }

        public PolicyAudience Audience { get; private set; } = PolicyAudience.Learner;

        public string Title { get; private set; } = string.Empty;

        public List<PolicySection> Sections { get; private set; } = new();

        public static Policy Create(PolicyType type, PolicyAudience audience, string title, IEnumerable<PolicySection> sections)
        {
            return new Policy
            {
                Type = type,
                Audience = audience,
                Title = title,
                Sections = sections.ToList()
            };
        }

        public void Update(string title, IEnumerable<PolicySection> sections)
        {
            Title = title;
            Sections = sections.ToList();
        }
    }
}
