using LMS.Domain.Enums;

namespace LMS.Application.Features.Coupons.DTOs
{
    public class CouponDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public DiscountType DiscountType { get; set; }
        public string DiscountTypeName => DiscountType.ToString();
        public decimal DiscountValue { get; set; }
        public DateTime? ExpiryDateUtc { get; set; }
        public int? MaxUsageCount { get; set; }
        public int UsedCount { get; set; }
        public Guid? SpecificPlanId { get; set; }
        public string? SpecificPlanName { get; set; }
        public decimal? MinPlanPrice { get; set; }
        public bool IsActive { get; set; }
        public bool IsExpired => ExpiryDateUtc.HasValue && DateTime.UtcNow > ExpiryDateUtc.Value;
        public DateTime CreatedAt { get; set; }
    }
}
