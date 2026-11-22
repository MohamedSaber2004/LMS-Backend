using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Features.Subscriptions;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Courses
{
    internal static class CoursesAccess
    {
        public static async Task<Guid> RequireLearnerIdAsync(
            ILmsDbContext context,
            ICurrentUserService currentUser,
            CancellationToken cancellationToken)
        {
            return await ActorOwnership.ResolveLearnerIdAsync(context, currentUser.UserId, cancellationToken)
                ?? throw new ForbiddenException(
                    LocalizationKeys.ExceptionMessages.LearnerProfileMissing, currentUser.UserId);
        }

        public static async Task RequireLessonAccessAsync(
            ILmsDbContext context,
            Lesson lesson,
            Guid? learnerId,
            CancellationToken cancellationToken)
        {
            if (await IsFreeTrialLessonAsync(context, lesson, cancellationToken))
            {
                return;
            }

            if (learnerId is null)
            {
                throw new ForbiddenException(LocalizationKeys.Courses.LessonLocked);
            }

            var categoryId = lesson.Course?.CategoryId
                ?? await context.Courses
                    .AsNoTracking()
                    .Where(course => course.Id == lesson.CourseId)
                    .Select(course => course.CategoryId)
                    .FirstOrDefaultAsync(cancellationToken);

            if (categoryId.HasValue)
            {
                if (await SubscriptionsValidation.HasActiveSubscriptionAsync(
                        context, learnerId.Value, categoryId.Value, DateTime.UtcNow, cancellationToken))
                {
                    return;
                }

                throw new ForbiddenException(LocalizationKeys.Subscriptions.SubscriptionRequired);
            }

            if (!await CoursesValidation.LearnerIsEnrolledAsync(
                    context, lesson.CourseId, learnerId.Value, cancellationToken))
            {
                throw new ForbiddenException(LocalizationKeys.Courses.LessonLocked);
            }
        }

        private static async Task<bool> IsFreeTrialLessonAsync(
            ILmsDbContext context,
            Lesson lesson,
            CancellationToken cancellationToken)
        {
            var isFreeTrialEnabled = lesson.Course?.IsFreeTrialEnabled
                ?? await context.Courses
                    .AsNoTracking()
                    .Where(course => course.Id == lesson.CourseId)
                    .Select(course => (bool?)course.IsFreeTrialEnabled)
                    .FirstOrDefaultAsync(cancellationToken)
                ?? false;

            if (!isFreeTrialEnabled)
            {
                return false;
            }

            var firstPublishedLessonId = await context.Lessons
                .AsNoTracking()
                .Where(item => item.CourseId == lesson.CourseId && item.IsActive)
                .OrderBy(item => item.Order)
                .ThenBy(item => item.CreatedAt)
                .ThenBy(item => item.Id)
                .Select(item => (Guid?)item.Id)
                .FirstOrDefaultAsync(cancellationToken);

            return firstPublishedLessonId == lesson.Id;
        }
    }
}
