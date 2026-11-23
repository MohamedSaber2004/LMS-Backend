using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Authentication
{
    internal static class DeviceLimitPolicy
    {
        public static async Task EnsureDeviceSlotAvailableAsync(
            ILmsDbContext context,
            Guid userId,
            DateTime nowUtc,
            CancellationToken cancellationToken)
        {
            var learnerId = await context.Learners
                .AsNoTracking()
                .Where(learner => learner.UserId == userId)
                .Select(learner => (Guid?)learner.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (learnerId is null)
            {
                return;
            }

            var hasActiveSubscription = await context.LearnerSubscriptions
                .AsNoTracking()
                .AnyAsync(subscription => subscription.LearnerId == learnerId.Value
                    && subscription.Status == SubscriptionStatus.Active
                    && subscription.StartsAtUtc <= nowUtc
                    && subscription.EndsAtUtc > nowUtc,
                    cancellationToken);

            if (!hasActiveSubscription)
            {
                return;
            }

            var activeSessions = await context.UserRefreshTokens
                .CountAsync(token => token.UserId == userId
                    && !token.IsRevoked
                    && token.ExpiryDate > nowUtc,
                    cancellationToken);

            if (activeSessions >= SubscriptionPlan.DeviceLimit)
            {
                throw new ForbiddenException(
                    LocalizationKeys.Authentication.DeviceLimitReached, SubscriptionPlan.DeviceLimit);
            }
        }
    }
}
