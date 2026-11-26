using LMS.Application.Common.Models;
using LMS.Application.Features.Coupons.DTOs;
using LMS.Domain.Enums;
using MediatR;
using System.Text.Json.Serialization;

namespace LMS.Application.Features.Coupons.Commands.UpdateCoupon
{
    public class UpdateCouponCommand : IRequest<Result<CouponDto>>
    {
        [JsonIgnore]
        public Guid Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public DiscountType DiscountType { get; set; }
        public decimal DiscountValue { get; set; }
        public DateTime? ExpiryDateUtc { get; set; }
        public int? MaxUsageCount { get; set; }
        public Guid? SpecificPlanId { get; set; }
        public decimal? MinPlanPrice { get; set; }
        public bool IsActive { get; set; }
    }
}
