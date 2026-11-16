using LMS.Application.Common.Models;
using LMS.Application.Features.Subscriptions.DTOs;
using MediatR;

namespace LMS.Application.Features.Subscriptions.Queries.GetMySubscriptions
{
    public class GetMySubscriptionsQuery
        : IRequest<Result<IReadOnlyCollection<LearnerSubscriptionDto>>>
    {
    }
}
