using LMS.Application.Common.Models;
using LMS.Application.Features.Subscriptions.DTOs;
using MediatR;

namespace LMS.Application.Features.Subscriptions.Queries.GetSubscriptionPlans
{
    public class GetSubscriptionPlansQuery
        : IRequest<Result<IReadOnlyCollection<SubscriptionPlanDto>>>
    {
    }
}
