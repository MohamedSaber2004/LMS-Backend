using FluentValidation;
using FluentValidation.Validators;
using LMS.Application.Common.Interfaces;
using LMS.Application.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Subscriptions.Commands.Admin.DeleteSubscriptionPlan
{
    public class DeleteSubscriptionPlanCommandValidator
        : AbstractValidator<DeleteSubscriptionPlanCommand>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public DeleteSubscriptionPlanCommandValidator(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;

            RuleFor(command => command.Id)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Subscriptions.PlanIdRequired].Value);

            RuleFor(command => command)
                .CustomAsync(ValidateUnusedAsync);
        }

        private async Task ValidateUnusedAsync(
            DeleteSubscriptionPlanCommand command,
            CustomContext context,
            CancellationToken cancellationToken)
        {
            if (command.Id == Guid.Empty)
            {
                return;
            }

            var subscriptionCount = await _context.LearnerSubscriptions
                .CountAsync(subscription => subscription.PlanId == command.Id, cancellationToken);

            if (subscriptionCount > 0)
            {
                context.AddFailure(
                    nameof(DeleteSubscriptionPlanCommand.Id),
                    _localizer[LocalizationKeys.Subscriptions.PlanInUse, subscriptionCount].Value);
            }
        }
    }
}
