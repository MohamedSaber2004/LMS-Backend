using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class CourseCategory : BaseEntity<Guid>
    {
        public string Name { get; private set; } = string.Empty;

        public int Order { get; private set; }

        public virtual ICollection<Course> Courses { get; private set; } = new List<Course>();

        public static CourseCategory Create(string name, int order)
        {
            return new CourseCategory
            {
                Name = name,
                Order = order
            };
        }

        public void Update(string name, int order)
        {
            Name = name;
            Order = order;
        }
    }
}
