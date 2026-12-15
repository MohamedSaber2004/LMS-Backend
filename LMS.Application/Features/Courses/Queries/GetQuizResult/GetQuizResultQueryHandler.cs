using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Courses.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Courses.Queries.GetQuizResult
{
    public class GetQuizResultQueryHandler : IRequestHandler<GetQuizResultQuery, Result<MobileQuizResultDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetQuizResultQueryHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<MobileQuizResultDto>> Handle(GetQuizResultQuery request, CancellationToken cancellationToken)
        {
            var learnerId = await CoursesAccess.RequireLearnerIdAsync(
                _context, _currentUserService, cancellationToken);

            var lesson = await _context.Lessons
                .AsNoTracking()
                .Include(l => l.Course)
                .FirstOrDefaultAsync(l => l.Id == request.LessonId && l.Course.IsActive, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Courses.LessonNotFound);

            await CoursesAccess.RequireLessonAccessAsync(
                _context, lesson, learnerId, cancellationToken);

            var previousQuizLessonIds = await _context.Lessons
                .AsNoTracking()
                .Where(l => l.CourseId == lesson.CourseId
                    && l.Order < lesson.Order
                    && _context.QuizQuestions.Any(q => q.LessonId == l.Id))
                .Select(l => l.Id)
                .ToListAsync(cancellationToken);

            if (previousQuizLessonIds.Count > 0)
            {
                var completedPreviousQuizCount = await _context.QuizAttempts
                    .AsNoTracking()
                    .Where(a => a.LearnerId == learnerId
                        && a.LessonId.HasValue
                        && previousQuizLessonIds.Contains(a.LessonId.Value))
                    .Select(a => a.LessonId!.Value)
                    .Distinct()
                    .CountAsync(cancellationToken);

                if (completedPreviousQuizCount < previousQuizLessonIds.Count)
                    throw new ForbiddenException(LocalizationKeys.Courses.PreviousLessonQuizzesRequired);
            }

            var attempt = await _context.QuizAttempts
                .AsNoTracking()
                .Where(a => a.LessonId == request.LessonId && a.LearnerId == learnerId)
                .OrderByDescending(a => a.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);

            var nextLessonId = await _context.Lessons
                .AsNoTracking()
                .Where(l => l.CourseId == lesson.CourseId && l.Order > lesson.Order)
                .OrderBy(l => l.Order)
                .Select(l => (Guid?)l.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (attempt is null)
            {
                var totalQuestions = await _context.QuizQuestions
                    .AsNoTracking()
                    .CountAsync(q => q.LessonId == request.LessonId, cancellationToken);

                return Result<MobileQuizResultDto>.Success(new MobileQuizResultDto
                {
                    LessonId = request.LessonId,
                    Score = 0,
                    TotalQuestions = totalQuestions,
                    Title = "Quiz not taken yet",
                    Subtitle = $"You haven't completed the quiz for {lesson.Title} yet.",
                    InfoMessage = nextLessonId.HasValue
                        ? "Your score never blocks the next lesson."
                        : "You have reached the end of this course.",
                    NextLessonId = nextLessonId,
                    CanRetake = totalQuestions > 0,
                    IsTakenBefore = false,
                    SubmittedAtUtc = default
                },
                _localizer[LocalizationKeys.Courses.QuizNotTakenYet].Value);
            }

            var (title, subtitle) = BuildFeedback(attempt.Score, attempt.TotalQuestions, lesson.Title);
            var infoMessage = nextLessonId.HasValue
                ? "Your score never blocks the next lesson."
                : "You have reached the end of this course.";

            return Result<MobileQuizResultDto>.Success(new MobileQuizResultDto
            {
                LessonId = request.LessonId,
                Score = attempt.Score,
                TotalQuestions = attempt.TotalQuestions,
                Title = title,
                Subtitle = subtitle,
                InfoMessage = infoMessage,
                NextLessonId = nextLessonId,
                CanRetake = attempt.TotalQuestions > 0,
                IsTakenBefore = true,
                SubmittedAtUtc = attempt.CreatedAt
            },
            _localizer[LocalizationKeys.Courses.QuizResultRetrievedSuccess].Value);
        }

        private static (string Title, string Subtitle) BuildFeedback(int score, int totalQuestions, string lessonTitle)
        {
            if (totalQuestions <= 0)
                return ("Quiz completed!", $"You finished the quiz for {lessonTitle}.");

            var percentage = (double)score / totalQuestions * 100;

            return percentage switch
            {
                >= 100 => ("Perfect score!", $"You answered all {totalQuestions} questions in {lessonTitle} correctly."),
                >= 70 => ("Great effort!", $"You got {score} out of {totalQuestions} correct in {lessonTitle}."),
                _ => ("Keep practicing!", $"You got {score} out of {totalQuestions} correct. One more try on {lessonTitle} and you're set.")
            };
        }
    }
}
