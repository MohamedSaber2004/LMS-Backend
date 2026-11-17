using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class Lesson : BaseEntity<Guid>
    {
        public Guid CourseId { get; private set; }
        public virtual Course Course { get; private set; } = null!;

        public string Title { get; private set; } = string.Empty;

        public string? VideoUrl { get; private set; }

        public string? StudyBookUrl { get; private set; }

        public int Order { get; private set; }

        public virtual ICollection<QuizQuestion> QuizQuestions { get; private set; } = new List<QuizQuestion>();

        public static Lesson Create(
            Guid courseId,
            string title,
            string? videoUrl,
            string? studyBookUrl,
            int order)
        {
            return new Lesson
            {
                CourseId = courseId,
                Title = title,
                VideoUrl = videoUrl,
                StudyBookUrl = studyBookUrl,
                Order = order
            };
        }

        public void Update(
            string title,
            string? videoUrl,
            string? studyBookUrl,
            int order)
        {
            Title = title;
            VideoUrl = videoUrl;
            StudyBookUrl = studyBookUrl;
            Order = order;
        }

        public void SetRecordedVideo(string videoUrl)
        {
            VideoUrl = videoUrl;
        }
    }
}
