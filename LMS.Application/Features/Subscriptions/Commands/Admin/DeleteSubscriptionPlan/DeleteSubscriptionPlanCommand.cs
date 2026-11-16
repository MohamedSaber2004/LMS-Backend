using LMS.Application.Common.Models;
using MediatR;

namespace LMS.Application.Features.Subscriptions.Commands.Admin.DeleteSubscriptionPlan
{
    public class DeleteSubscriptionPlanCommand : IRequest<Result<string>>
    {
        public Guid Id { get; set; }
    }
}
