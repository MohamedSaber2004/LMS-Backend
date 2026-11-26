using LMS.Application.Common.Models;
using LMS.Application.Features.Coupons.DTOs;
using LMS.Domain.Enums;
using MediatR;

namespace LMS.Application.Features.Coupons.Commands.CreateCoupon
{
    public class CreateCouponCommand : IRequest<Result<CouponDto>>
    {
        public string Code { get; set; } = string.Empty;
        public DiscountType DiscountType { get; set; }
        public decimal DiscountValue { get; set; }
        public DateTime? ExpiryDateUtc { get; set; }
        public int? MaxUsageCount { get; set; }
        public Guid? SpecificPlanId { get; set; }
        public decimal? MinPlanPrice { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
