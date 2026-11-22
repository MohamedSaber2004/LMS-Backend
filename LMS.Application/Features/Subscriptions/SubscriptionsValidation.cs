using LMS.Application.Common.Interfaces;
using LMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Subscriptions
{
    internal static class SubscriptionsValidation
    {
        public static Task<bool> HasActiveSubscriptionAsync(
            ILmsDbContext context,
            Guid learnerId,
            Guid categoryId,
            DateTime nowUtc,
            CancellationToken cancellationToken)
        {
            return context.LearnerSubscriptions
                .AsNoTracking()
                .AnyAsync(
                    subscription => subscription.LearnerId == learnerId
                        && subscription.Status == SubscriptionStatus.Active
                        && subscription.StartsAtUtc <= nowUtc
                        && subscription.EndsAtUtc > nowUtc
                        && (subscription.CategoryId == categoryId
                            || (subscription.CategoryId == null
                                && subscription.Plan.CategoryId == categoryId)),
                    cancellationToken);
        }
    }
}
