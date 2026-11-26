using FluentValidation;
using LMS.Application.Common.Models;
using LMS.Application.Features.Coupons.DTOs;

namespace LMS.Application.Features.Coupons.Queries.GetCoupons
{
    public class GetCouponsQueryValidator : AbstractValidator<GetCouponsQuery>
    {
        public GetCouponsQueryValidator()
        {
            RuleFor(q => q.PageNumber)
                .GreaterThanOrEqualTo(1);

            RuleFor(q => q.PageSize)
                .InclusiveBetween(1, PagginatedResult<CouponDto>.MaxPageSize);
        }
    }
}
