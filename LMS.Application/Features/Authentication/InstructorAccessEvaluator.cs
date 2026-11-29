using LMS.Application.Common.Interfaces;
using LMS.Application.Features.Onboarding;
using LMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Authentication
{
    public sealed record InstructorAccessState(
        Guid? InstructorId,
        InstructorApplicationStatus? ApplicationStatus,
        bool IsApproved,
        bool RequiresOnboarding,
        bool OnboardingCompleted,
        int OnboardingPendingQuestions,
        bool CanAccessDashboard);

    public static class InstructorAccessEvaluator
    {
        public static async Task<InstructorAccessState> EvaluateAsync(
            ILmsDbContext context,
            Guid userId,
            bool isInstructor,
            bool isEmailVerified,
            CancellationToken cancellationToken)
        {
            if (!isInstructor)
            {
                return new InstructorAccessState(
                    InstructorId: null,
                    ApplicationStatus: null,
                    IsApproved: true,
                    RequiresOnboarding: false,
                    OnboardingCompleted: true,
                    OnboardingPendingQuestions: 0,
                    CanAccessDashboard: isEmailVerified);
            }

            var instructorData = await context.Instructors
                .AsNoTracking()
                .Where(instructor => instructor.UserId == userId)
                .Select(instructor => new
                {
                    instructor.Id,
                    Status = instructor.Application != null
                        ? (InstructorApplicationStatus?)instructor.Application.Status
                        : null
                })
                .FirstOrDefaultAsync(cancellationToken);

            var isApproved = instructorData?.Status == InstructorApplicationStatus.Approved;

            if (!isApproved)
            {
                // Onboarding only applies after approval; clients key off ApplicationStatus meanwhile.
                return new InstructorAccessState(
                    instructorData?.Id,
                    instructorData?.Status,
                    IsApproved: false,
                    RequiresOnboarding: false,
                    OnboardingCompleted: true,
                    OnboardingPendingQuestions: 0,
                    CanAccessDashboard: false);
            }

            var evaluation = await InstructorOnboardingEvaluator.EvaluateAsync(
                context, userId, cancellationToken);

            var requiresOnboarding = evaluation.TotalQuestions > 0 && !evaluation.IsCompleted;

            return new InstructorAccessState(
                instructorData!.Id,
                instructorData.Status,
                IsApproved: true,
                RequiresOnboarding: requiresOnboarding,
                OnboardingCompleted: evaluation.IsCompleted,
                OnboardingPendingQuestions: evaluation.PendingQuestions,
                CanAccessDashboard: isEmailVerified && !requiresOnboarding);
        }
    }
}
