using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class SubscriptionPlan : BaseEntity<Guid>
    {
        public string Name { get; private set; } = string.Empty;

        public Guid? CategoryId { get; private set; }

        public virtual CourseCategory? Category { get; private set; }

        public string? Description { get; private set; }

        public decimal Price { get; private set; }

        public int DurationDays { get; private set; } = 30;

        public const int DeviceLimit = 2;

        public bool IncludesBooks { get; private set; }

        public bool IncludesQuizzes { get; private set; }

        public bool IncludesAiAgent { get; private set; }

        public virtual ICollection<LearnerSubscription> Subscriptions { get; private set; }
            = new List<LearnerSubscription>();

        public static SubscriptionPlan Create(
            string name,
            Guid? categoryId,
            string? description,
            decimal price,
            int durationDays,
            bool includesBooks,
            bool includesQuizzes,
            bool includesAiAgent)
        {
            return new SubscriptionPlan
            {
                Name = name,
                CategoryId = categoryId,
                Description = description,
                Price = price,
                DurationDays = durationDays,
                IncludesBooks = includesBooks,
                IncludesQuizzes = includesQuizzes,
                IncludesAiAgent = includesAiAgent
            };
        }

        public void Update(
            string name,
            Guid? categoryId,
            string? description,
            decimal price,
            int durationDays,
            bool includesBooks,
            bool includesQuizzes,
            bool includesAiAgent)
        {
            Name = name;
            CategoryId = categoryId;
            Description = description;
            Price = price;
            DurationDays = durationDays;
            IncludesBooks = includesBooks;
            IncludesQuizzes = includesQuizzes;
            IncludesAiAgent = includesAiAgent;
        }
    }
}
