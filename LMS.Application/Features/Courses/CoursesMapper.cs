using LMS.Application.Features.Courses.DTOs;
using LMS.Domain.Entities;

namespace LMS.Application.Features.Courses
{
    public static class CoursesMapper
    {
        public static CourseListItemDto ToListItemDto(Course course, int lessonCount) => new()
        {
            Id = course.Id,
            CategoryId = course.CategoryId,
            CategoryName = course.Category?.Name,
            Title = course.Title,
            Description = course.Description,
            CoverUrl = course.CoverUrl,
            Level = course.Level,
            Order = course.Order,
            Price = course.Price,
            IsFreeTrialEnabled = course.IsFreeTrialEnabled,
            LessonCount = lessonCount,
            IsActive = course.IsActive
        };

        public static CourseDetailDto ToDetailDto(Course course, bool isEnrolled) => new()
        {
            Id = course.Id,
            CategoryId = course.CategoryId,
            CategoryName = course.Category?.Name,
            Title = course.Title,
            Description = course.Description,
            CoverUrl = course.CoverUrl,
            Level = course.Level,
            Order = course.Order,
            Price = course.Price,
            IsFreeTrialEnabled = course.IsFreeTrialEnabled,
            Experts = course.Experts
                .OrderBy(expert => expert.CreatedAt)
                .Select(ToExpertDto)
                .ToArray(),
            IsEnrolled = isEnrolled,
            Lessons = course.Lessons
                .Where(lesson => lesson.IsActive)
                .OrderBy(lesson => lesson.Order)
                .Select(ToLessonListItemDto)
                .ToArray()
        };

        public static LessonListItemDto ToLessonListItemDto(Lesson lesson) => new()
        {
            Id = lesson.Id,
            Title = lesson.Title,
            Order = lesson.Order,
            HasStudyBook = !string.IsNullOrWhiteSpace(lesson.StudyBookUrl),
            HasVideo = !string.IsNullOrWhiteSpace(lesson.VideoUrl)
        };

        public static CourseExpertDto ToExpertDto(CourseExpert expert) => new()
        {
            Id = expert.Id,
            Name = expert.Name,
            YearsOfExperience = expert.YearsOfExperience,
            Education = expert.Education,
            Certificates = expert.Certificates
                .OrderBy(certificate => certificate.FileName)
                .Select(certificate => certificate.FileName)
                .ToArray(),
            Contact = expert.Contact
        };

        public static CourseAdminDetailDto ToAdminDetailDto(Course course) => new()
        {
            Id = course.Id,
            CategoryId = course.CategoryId,
            CategoryName = course.Category?.Name,
            Title = course.Title,
            Description = course.Description,
            CoverUrl = course.CoverUrl,
            Level = course.Level,
            Order = course.Order,
            Price = course.Price,
            IsFreeTrialEnabled = course.IsFreeTrialEnabled,
            Experts = course.Experts
                .OrderBy(expert => expert.CreatedAt)
                .Select(ToExpertDto)
                .ToArray(),
            IsActive = course.IsActive,
            Lessons = course.Lessons
                .OrderBy(lesson => lesson.Order)
                .Select(ToAdminLessonDto)
                .ToArray()
        };

        public static LessonAdminDto ToAdminLessonDto(Lesson lesson) => new()
        {
            Id = lesson.Id,
            Title = lesson.Title,
            VideoUrl = lesson.VideoUrl ?? string.Empty,
            StudyBookUrl = lesson.StudyBookUrl,
            Order = lesson.Order,
            IsActive = lesson.IsActive,
            QuizQuestions = lesson.QuizQuestions
                .OrderBy(question => question.Order)
                .Select(ToAdminQuestionDto)
                .ToArray()
        };

        public static QuizQuestionAdminDto ToAdminQuestionDto(QuizQuestion question) => new()
        {
            Id = question.Id,
            Text = question.Text,
            Order = question.Order,
            IsActive = question.IsActive,
            Options = question.Options
                .OrderBy(option => option.Order)
                .Select(option => new QuizOptionAdminDto
                {
                    Id = option.Id,
                    Text = option.Text,
                    IsCorrect = option.IsCorrect,
                    Order = option.Order
                })
                .ToArray()
        };

        public static QuizQuestionDto ToQuestionDto(QuizQuestion question) => new()
        {
            Id = question.Id,
            Text = question.Text,
            Order = question.Order,
            Options = question.Options
                .Where(option => option.IsActive)
                .OrderBy(option => option.Order)
                .Select(option => new QuizOptionDto
                {
                    Id = option.Id,
                    Text = option.Text,
                    Order = option.Order
                })
                .ToArray()
        };

        public static LessonProgressDto ToProgressDto(LessonProgress progress) => new()
        {
            LastWatchedSeconds = progress.LastWatchedSeconds,
            IsCompleted = progress.IsCompleted,
            CompletedAt = progress.CompletedAt
        };

        public static QuizResultDto ToResultDto(QuizAttempt attempt) => new()
        {
            Score = attempt.Score,
            TotalQuestions = attempt.TotalQuestions,
            SubmittedAtUtc = attempt.CreatedAt,
            Answers = attempt.Answers
                .Select(answer => new QuizAttemptAnswerDto
                {
                    QuestionId = answer.QuestionId,
                    SelectedOptionId = answer.SelectedOptionId
                })
                .ToArray()
        };
    }
}
