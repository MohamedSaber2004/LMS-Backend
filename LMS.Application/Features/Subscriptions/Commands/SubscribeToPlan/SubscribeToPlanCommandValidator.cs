using FluentValidation;
using LMS.Application.Common.Interfaces;
using LMS.Application.Localization;
using LMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Subscriptions.Commands.SubscribeToPlan
{
    public class SubscribeToPlanCommandValidator
        : AbstractValidator<SubscribeToPlanCommand>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public SubscribeToPlanCommandValidator(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;

            RuleFor(command => command.PlanId)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Subscriptions.PlanIdRequired].Value)
                .MustAsync(async (planId, cancellationToken) =>
                {
                    return await context.SubscriptionPlans
                        .AsNoTracking()
                        .AnyAsync(plan => plan.Id == planId && plan.IsActive, cancellationToken);
                })
                .WithMessage(localizer[LocalizationKeys.Subscriptions.PlanUnavailable].Value);
        }
    }
}
