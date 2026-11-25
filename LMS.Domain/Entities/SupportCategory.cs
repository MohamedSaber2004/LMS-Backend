using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class SupportCategory : BaseEntity<Guid>
    {
        public string Name { get; private set; } = string.Empty;
        public string? Description { get; private set; }
        public int Order { get; private set; }

        public virtual ICollection<SupportTicket> Tickets { get; private set; } = new List<SupportTicket>();

        public static SupportCategory Create(string name, int order, string? description = null)
        {
            return new SupportCategory
            {
                Name = name,
                Order = order,
                Description = description
            };
        }

        public void Update(string name, int order, string? description = null, bool isActive = true)
        {
            Name = name;
            Order = order;
            Description = description;
            if (isActive)
            {
                Active();
            }
            else
            {
                Deactive();
            }
        }
    }
}
