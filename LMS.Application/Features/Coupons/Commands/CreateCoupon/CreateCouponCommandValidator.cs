using FluentValidation;
using LMS.Application.Common.Interfaces;
using LMS.Application.Localization;
using LMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Coupons.Commands.CreateCoupon
{
    public class CreateCouponCommandValidator : AbstractValidator<CreateCouponCommand>
    {
        private const int CodeMaxLength = 50;

        public CreateCouponCommandValidator(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            RuleFor(c => c.Code)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Coupons.CodeRequired].Value)
                .MaximumLength(CodeMaxLength)
                .WithMessage(localizer[LocalizationKeys.Coupons.CodeTooLong, CodeMaxLength].Value);

            RuleFor(c => c.DiscountType)
                .IsInEnum()
                .WithMessage(localizer[LocalizationKeys.Coupons.DiscountTypeInvalid].Value);

            RuleFor(c => c.DiscountValue)
                .GreaterThan(0)
                .WithMessage(localizer[LocalizationKeys.Coupons.DiscountValueInvalid].Value);

            When(c => c.DiscountType == DiscountType.Percentage, () =>
            {
                RuleFor(c => c.DiscountValue)
                    .LessThanOrEqualTo(100)
                    .WithMessage(localizer[LocalizationKeys.Coupons.DiscountValueInvalid].Value);
            });

            When(c => c.ExpiryDateUtc.HasValue, () =>
            {
                RuleFor(c => c.ExpiryDateUtc!.Value)
                    .GreaterThan(DateTime.UtcNow)
                    .WithMessage(localizer[LocalizationKeys.Coupons.ExpiryDateInvalid].Value);
            });

            When(c => c.MaxUsageCount.HasValue, () =>
            {
                RuleFor(c => c.MaxUsageCount!.Value)
                    .GreaterThan(0)
                    .WithMessage(localizer[LocalizationKeys.Coupons.MaxUsageInvalid].Value);
            });

            When(c => c.MinPlanPrice.HasValue, () =>
            {
                RuleFor(c => c.MinPlanPrice!.Value)
                    .GreaterThanOrEqualTo(0)
                    .WithMessage(localizer[LocalizationKeys.Coupons.MinPlanPriceInvalid].Value);
            });

            RuleFor(c => c.Code)
                .MustAsync(async (code, ct) =>
                {
                    if (string.IsNullOrWhiteSpace(code)) return true;
                    var normalized = code.Trim().ToUpperInvariant();
                    return !await context.Coupons.AnyAsync(cp => cp.Code == normalized, ct);
                })
                .WithMessage(localizer[LocalizationKeys.Coupons.AlreadyExists].Value);

            When(c => c.SpecificPlanId.HasValue, () =>
            {
                RuleFor(c => c.SpecificPlanId!.Value)
                    .MustAsync(async (planId, ct) =>
                    {
                        return await context.SubscriptionPlans.AnyAsync(p => p.Id == planId, ct);
                    })
                    .WithMessage(localizer[LocalizationKeys.Coupons.NotApplicableToPlan].Value);
            });
        }
    }
}
