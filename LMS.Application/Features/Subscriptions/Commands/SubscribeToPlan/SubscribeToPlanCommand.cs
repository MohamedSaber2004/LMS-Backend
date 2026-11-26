using LMS.Application.Common.Models;
using LMS.Application.Features.Subscriptions.DTOs;
using MediatR;

namespace LMS.Application.Features.Subscriptions.Commands.SubscribeToPlan
{
    public class SubscribeToPlanCommand : IRequest<Result<LearnerSubscriptionDto>>
    {
        public Guid PlanId { get; set; }
        public string? CouponCode { get; set; }
    }
}
