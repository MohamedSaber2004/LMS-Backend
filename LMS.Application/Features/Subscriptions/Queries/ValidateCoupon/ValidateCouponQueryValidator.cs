using FluentValidation;
using LMS.Application.Localization;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Subscriptions.Queries.ValidateCoupon
{
    public class ValidateCouponQueryValidator : AbstractValidator<ValidateCouponQuery>
    {
        public ValidateCouponQueryValidator(IStringLocalizer<Messages> localizer)
        {
            RuleFor(x => x.PlanId)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Subscriptions.PlanIdRequired].Value);

            RuleFor(x => x.CouponCode)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Coupons.CodeRequired].Value)
                .MaximumLength(50)
                .WithMessage(localizer[LocalizationKeys.Coupons.CodeTooLong].Value);
        }
    }
}
