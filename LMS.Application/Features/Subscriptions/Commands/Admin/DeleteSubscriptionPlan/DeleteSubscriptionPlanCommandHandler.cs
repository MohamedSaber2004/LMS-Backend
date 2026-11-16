using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Subscriptions.Commands.Admin.DeleteSubscriptionPlan
{
    public class DeleteSubscriptionPlanCommandHandler
        : IRequestHandler<DeleteSubscriptionPlanCommand, Result<string>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public DeleteSubscriptionPlanCommandHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<string>> Handle(
            DeleteSubscriptionPlanCommand request,
            CancellationToken cancellationToken)
        {
            var exists = await _context.SubscriptionPlans
                .AnyAsync(item => item.Id == request.Id, cancellationToken);

            if (!exists)
            {
                throw new NotFoundException(LocalizationKeys.Subscriptions.PlanNotFound);
            }

            await _context.SubscriptionPlans
                .Where(item => item.Id == request.Id)
                .ExecuteDeleteAsync(cancellationToken);

            var message = _localizer[LocalizationKeys.Subscriptions.PlanDeletedSuccess].Value;
            return Result<string>.Success(message, message);
        }
    }
}
