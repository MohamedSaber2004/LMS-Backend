using LMS.Application.Common.Models;
using LMS.Application.Features.Subscriptions.DTOs;
using MediatR;

namespace LMS.Application.Features.Subscriptions.Commands.Admin.UpdateSubscriptionPlan
{
    public class UpdateSubscriptionPlanCommand : IRequest<Result<SubscriptionPlanDto>>
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public Guid? CategoryId { get; set; }

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public int DurationDays { get; set; } = 30;

        public bool IncludesBooks { get; set; }

        public bool IncludesQuizzes { get; set; }

        public bool IncludesAiAgent { get; set; }

        public int DeviceLimit { get; set; } = 1;

        public bool IsActive { get; set; } = true;
    }
}
