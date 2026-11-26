using FluentValidation;
using LMS.Application.Localization;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Coupons.Commands.DeleteCoupon
{
    public class DeleteCouponCommandValidator : AbstractValidator<DeleteCouponCommand>
    {
        public DeleteCouponCommandValidator(IStringLocalizer<Messages> localizer)
        {
            RuleFor(c => c.Id)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Coupons.NotFound].Value);
        }
    }
}
