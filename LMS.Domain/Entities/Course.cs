using LMS.Domain.Common;
using LMS.Domain.Enums;

namespace LMS.Domain.Entities
{
    public class Course : BaseEntity<Guid>
    {
        public Guid? CategoryId { get; private set; }

        public virtual CourseCategory? Category { get; private set; }

        public string Title { get; private set; } = string.Empty;

        public string Description { get; private set; } = string.Empty;

        public string? CoverUrl { get; private set; }

        public CourseLevel Level { get; private set; }

        public decimal Price { get; private set; }

        public int Order { get; private set; }

        public bool IsFreeTrialEnabled { get; private set; } = true;

        public virtual ICollection<Lesson> Lessons { get; private set; } = new List<Lesson>();

        public virtual ICollection<CourseInstructor> CourseInstructors { get; private set; } = new List<CourseInstructor>();

        public virtual ICollection<CourseEnrollment> Enrollments { get; private set; } = new List<CourseEnrollment>();

        public virtual ICollection<QuizQuestion> FinalQuizQuestions { get; private set; } = new List<QuizQuestion>();

        public virtual ICollection<QuizAttempt> QuizAttempts { get; private set; } = new List<QuizAttempt>();

        public static Course Create(
            Guid? categoryId,
            string title,
            string description,
            string? coverUrl,
            CourseLevel level,
            int order,
            decimal price,
            bool isFreeTrialEnabled)
        {
            return new Course
            {
                CategoryId = categoryId,
                Title = title,
                Description = description,
                CoverUrl = coverUrl,
                Level = level,
                Order = order,
                Price = price,
                IsFreeTrialEnabled = isFreeTrialEnabled
            };
        }

        public void AssignCategory(Guid? categoryId)
        {
            CategoryId = categoryId;
        }

        public void Update(
            Guid? categoryId,
            string title,
            string description,
            string? coverUrl,
            CourseLevel level,
            int order,
            decimal price,
            bool isFreeTrialEnabled)
        {
            CategoryId = categoryId;
            Title = title;
            Description = description;
            CoverUrl = coverUrl;
            Level = level;
            Order = order;
            Price = price;
            IsFreeTrialEnabled = isFreeTrialEnabled;
        }
    }
}
