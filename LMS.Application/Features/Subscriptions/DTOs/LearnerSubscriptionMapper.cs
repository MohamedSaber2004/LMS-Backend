using LMS.Domain.Entities;

namespace LMS.Application.Features.Subscriptions.DTOs
{
    public static class LearnerSubscriptionMapper
    {
        public static LearnerSubscriptionDto Map(
            LearnerSubscription subscription,
            SubscriptionPlan plan,
            string? categoryName,
            DateTime nowUtc)
        {
            return new LearnerSubscriptionDto
            {
                Id = subscription.Id,
                PlanId = subscription.PlanId,
                PlanName = plan.Name,
                CategoryId = subscription.CategoryId ?? plan.CategoryId,
                CategoryName = categoryName,
                StartsAtUtc = subscription.StartsAtUtc,
                EndsAtUtc = subscription.EndsAtUtc,
                Status = subscription.Status,
                IsActiveNow = subscription.IsActiveAt(nowUtc),
                IncludesBooks = plan.IncludesBooks,
                IncludesQuizzes = plan.IncludesQuizzes,
                IncludesAiAgent = plan.IncludesAiAgent,
                DeviceLimit = SubscriptionPlan.DeviceLimit
            };
        }
    }
}
