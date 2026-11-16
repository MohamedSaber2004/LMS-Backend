using FluentValidation;
using FluentValidation.Validators;
using LMS.Application.Common.Interfaces;
using LMS.Application.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Subscriptions.Commands.Admin.UpdateSubscriptionPlan
{
    public class UpdateSubscriptionPlanCommandValidator
        : AbstractValidator<UpdateSubscriptionPlanCommand>
    {
        private const int NameMaxLength = 150;
        private const int DescriptionMaxLength = 1000;

        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public UpdateSubscriptionPlanCommandValidator(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;

            RuleFor(command => command.Id)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Subscriptions.PlanIdRequired].Value);

            RuleFor(command => command.Name)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Subscriptions.PlanNameRequired].Value)
                .MaximumLength(NameMaxLength)
                .WithMessage(localizer[LocalizationKeys.Subscriptions.PlanNameTooLong, NameMaxLength].Value);

            RuleFor(command => command.Description)
                .MaximumLength(DescriptionMaxLength)
                .WithMessage(localizer[LocalizationKeys.Subscriptions.PlanDescriptionTooLong, DescriptionMaxLength].Value);

            RuleFor(command => command.Price)
                .GreaterThan(0)
                .WithMessage(localizer[LocalizationKeys.Subscriptions.PlanPriceInvalid].Value);

            RuleFor(command => command.DurationDays)
                .GreaterThanOrEqualTo(1)
                .WithMessage(localizer[LocalizationKeys.Subscriptions.PlanDurationInvalid].Value);

            RuleFor(command => command.DeviceLimit)
                .GreaterThanOrEqualTo(1)
                .WithMessage(localizer[LocalizationKeys.Subscriptions.PlanDeviceLimitInvalid].Value);

            RuleFor(command => command.CategoryId)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Subscriptions.PlanCategoryRequired].Value);

            RuleFor(command => command)
                .CustomAsync(ValidateCategoryAsync);
        }

        private async Task ValidateCategoryAsync(
            UpdateSubscriptionPlanCommand command,
            CustomContext context,
            CancellationToken cancellationToken)
        {
            if (command.CategoryId is null || command.CategoryId == Guid.Empty)
            {
                return;
            }

            var categoryExists = await _context.CourseCategories
                .AsNoTracking()
                .AnyAsync(category => category.Id == command.CategoryId.Value, cancellationToken);

            if (!categoryExists)
            {
                context.AddFailure(
                    nameof(UpdateSubscriptionPlanCommand.CategoryId),
                    _localizer[LocalizationKeys.Subscriptions.PlanCategoryNotFound].Value);
                return;
            }

            var duplicateExists = await _context.SubscriptionPlans
                .AsNoTracking()
                .AnyAsync(
                    plan => plan.CategoryId == command.CategoryId.Value
                        && plan.Id != command.Id,
                    cancellationToken);

            if (duplicateExists)
            {
                context.AddFailure(
                    nameof(UpdateSubscriptionPlanCommand.CategoryId),
                    _localizer[LocalizationKeys.Subscriptions.DuplicatePlanForCategory].Value);
            }
        }
    }
}
