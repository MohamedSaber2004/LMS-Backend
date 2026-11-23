using LMS.Domain.Entities;

namespace LMS.Application.Features.Subscriptions.DTOs
{
    public static class SubscriptionPlanMapper
    {
        public static SubscriptionPlanDto Map(SubscriptionPlan plan, string? categoryName)
        {
            return new SubscriptionPlanDto
            {
                Id = plan.Id,
                Name = plan.Name,
                CategoryId = plan.CategoryId,
                CategoryName = categoryName,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
                IncludesBooks = plan.IncludesBooks,
                IncludesQuizzes = plan.IncludesQuizzes,
                IncludesAiAgent = plan.IncludesAiAgent,
                DeviceLimit = SubscriptionPlan.DeviceLimit,
                IsActive = plan.IsActive,
                CreatedAt = plan.CreatedAt
            };
        }
    }
}
