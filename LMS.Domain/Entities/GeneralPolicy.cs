using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class GeneralPolicy : BaseEntity<Guid>
    {
        public string Title { get; private set; } = string.Empty;

        public List<PolicySection> Sections { get; private set; } = new();

        public static GeneralPolicy Create(string title, IEnumerable<PolicySection> sections)
        {
            return new GeneralPolicy
            {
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
