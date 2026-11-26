using LMS.Application.Common.Models;
using LMS.Application.Features.Coupons.DTOs;
using LMS.Domain.Enums;
using MediatR;

namespace LMS.Application.Features.Coupons.Queries.GetCoupons
{
    public class GetCouponsQuery : IRequest<Result<PagginatedResult<CouponDto>>>
    {
        public string? Search { get; set; }
        public DiscountType? DiscountType { get; set; }
        public bool? IsActive { get; set; }
        public Guid? SpecificPlanId { get; set; }
        public bool? IsExpired { get; set; }
        public int PageNumber { get; set; } = PagginatedResult<CouponDto>.DefaultPageNumber;
        public int PageSize { get; set; } = PagginatedResult<CouponDto>.DefaultPageSize;
    }
}
