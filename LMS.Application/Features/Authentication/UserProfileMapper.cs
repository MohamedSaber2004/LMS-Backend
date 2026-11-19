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
            Guid? instructorId = null;
            Guid? learnerId = null;
            InstructorApplicationStatus? applicationStatus = null;
            var isApproved = false;

            if (isInstructor)
            {
                var instructorData = await context.Instructors
                    .Where(instructor => instructor.UserId == user.Id)
                    .Select(instructor => new
                    {
                        instructor.Id,
                        Status = instructor.Application != null ? (InstructorApplicationStatus?)instructor.Application.Status : null
                    })
                    .FirstOrDefaultAsync(cancellationToken);

                if (instructorData != null)
                {
                    instructorId = instructorData.Id;
                    applicationStatus = instructorData.Status;
                    isApproved = instructorData.Status == InstructorApplicationStatus.Approved;
                }
            }
            else
            {
                isApproved = true;
            }

            if (isLearner)
            {
                learnerId = await context.Learners
                    .Where(learner => learner.UserId == user.Id)
                    .Select(learner => (Guid?)learner.Id)
                    .FirstOrDefaultAsync(cancellationToken);
            }

            var isEmailVerified = user.EmailConfirmed;
            var canAccessDashboard = isEmailVerified && isApproved;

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
                InstructorId = instructorId,
                LearnerId = learnerId,
                IsEmailVerified = isEmailVerified,
                IsApproved = isApproved,
                CanAccessDashboard = canAccessDashboard,
                ApplicationStatus = applicationStatus
            };
        }
    }
}
