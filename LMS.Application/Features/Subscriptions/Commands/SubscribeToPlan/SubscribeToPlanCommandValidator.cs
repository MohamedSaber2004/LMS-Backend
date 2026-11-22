using FluentValidation;
using LMS.Application.Common.Interfaces;
using LMS.Application.Localization;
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
                .Cascade(CascadeMode.StopOnFirstFailure)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Subscriptions.PlanIdRequired].Value)
                .CustomAsync(async (planId, context, cancellationToken) =>
                {
                    var plan = await _context.SubscriptionPlans
                        .AsNoTracking()
                        .Where(item => item.Id == planId)
                        .Select(item => new { item.IsActive, item.CategoryId })
                        .FirstOrDefaultAsync(cancellationToken);

                    if (plan is null || !plan.IsActive)
                    {
                        context.AddFailure(localizer[LocalizationKeys.Subscriptions.PlanUnavailable].Value);
                        return;
                    }

                    if (!plan.CategoryId.HasValue)
                    {
                        context.AddFailure(
                            localizer[LocalizationKeys.Subscriptions.PlanCategoryUnavailable].Value);
                    }
                });
        }
    }
}
