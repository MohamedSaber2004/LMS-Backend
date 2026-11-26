using LMS.Domain.Enums;

namespace LMS.Application.Features.Subscriptions.DTOs
{
    public class CouponValidationResultDto
    {
        public string CouponCode { get; set; } = string.Empty;
        public DiscountType DiscountType { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal OriginalPrice { get; set; }
        public decimal Discount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal FinalPrice { get; set; }
        public bool IsValid { get; set; }
        public string? Message { get; set; }
    }
}
