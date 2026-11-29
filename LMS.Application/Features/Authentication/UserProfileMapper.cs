using LMS.Application.Common.Interfaces;
using LMS.Application.Features.Authentication.DTOs;
using LMS.Application.Common.Helpers;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Authentication
{
    public static class UserProfileMapper
    {
        public static async Task<UserProfileDto> ToDtoAsync(
            ILmsDbContext context,
            ApplicationUser user,
            IList<string> roles,
            CancellationToken cancellationToken)
        {
            var countryName = user.CountryId.HasValue
                ? await context.Countries
                    .Where(country => country.Id == user.CountryId.Value)
                    .Select(country => country.CountryEnName)
                    .FirstOrDefaultAsync(cancellationToken)
                : null;

            var timezoneId = await CountryTimezoneResolver.ResolveAsync(
                context, user.CountryId, user.PhoneNumber, cancellationToken);

            var isInstructor = roles.Any(r => string.Equals(r, nameof(UserType.Instructor), StringComparison.OrdinalIgnoreCase));
            var isLearner = !isInstructor
                && roles.Any(r => string.Equals(r, nameof(UserType.Learner), StringComparison.OrdinalIgnoreCase));
            Guid? learnerId = null;

            if (isLearner)
            {
                learnerId = await context.Learners
                    .Where(learner => learner.UserId == user.Id)
                    .Select(learner => (Guid?)learner.Id)
                    .FirstOrDefaultAsync(cancellationToken);
            }

            var isEmailVerified = user.EmailConfirmed;
            var access = await InstructorAccessEvaluator.EvaluateAsync(
                context, user.Id, isInstructor, isEmailVerified, cancellationToken);

            return new UserProfileDto(
                user.Id,
                user.Email ?? string.Empty,
                user.FullName,
                user.ProfilePictureUrl,
                user.CountryId,
                countryName,
                user.Language,
                roles,
                user.CreatedAt)
            {
                TimezoneId = timezoneId,
                InstructorId = access.InstructorId,
                LearnerId = learnerId,
                IsEmailVerified = isEmailVerified,
                IsApproved = access.IsApproved,
                CanAccessDashboard = access.CanAccessDashboard,
                ApplicationStatus = access.ApplicationStatus,
                RequiresOnboarding = access.RequiresOnboarding,
                OnboardingCompleted = access.OnboardingCompleted,
                OnboardingPendingQuestions = access.OnboardingPendingQuestions
            };
        }
    }
}
