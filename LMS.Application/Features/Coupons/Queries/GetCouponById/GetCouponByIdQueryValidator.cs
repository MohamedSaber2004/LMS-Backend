using FluentValidation;
using LMS.Application.Localization;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Coupons.Queries.GetCouponById
{
    public class GetCouponByIdQueryValidator : AbstractValidator<GetCouponByIdQuery>
    {
        public GetCouponByIdQueryValidator(IStringLocalizer<Messages> localizer)
        {
            RuleFor(q => q.Id)
                .NotEmpty()
                .WithMessage(localizer[LocalizationKeys.Coupons.NotFound].Value);
        }
    }
}
