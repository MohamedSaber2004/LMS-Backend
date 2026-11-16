using LMS.Application.Common.Models;
using LMS.Application.Features.Subscriptions.DTOs;
using MediatR;

namespace LMS.Application.Features.Subscriptions.Queries.GetActiveSubscriptionPlans
{
    public class GetActiveSubscriptionPlansQuery
        : IRequest<Result<IReadOnlyCollection<SubscriptionPlanDto>>>
    {
    }
}
