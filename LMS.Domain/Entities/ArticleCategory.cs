using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class ArticleCategory : BaseEntity<Guid>
    {
        public string Name { get; private set; } = string.Empty;
        public string? Description { get; private set; }
        public bool IsActive { get; private set; } = true;

        public ICollection<Article> Articles { get; private set; } = new List<Article>();

        public static ArticleCategory Create(string name, string? description, bool isActive = true)
        {
            return new ArticleCategory
            {
                Name = name,
                Description = description,
                IsActive = isActive
            };
        }

        public void Update(string name, string? description, bool isActive)
        {
            Name = name;
            Description = description;
            IsActive = isActive;
        }
    }
}
