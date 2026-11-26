namespace LMS.Application.Features.Coupons.DTOs
{
    public class CouponUsageDto
    {
        public Guid Id { get; set; }
        public Guid CouponId { get; set; }
        public Guid LearnerId { get; set; }
        public string? LearnerName { get; set; }
        public string? LearnerEmail { get; set; }
        public Guid PlanId { get; set; }
        public string? PlanName { get; set; }
        public decimal DiscountApplied { get; set; }
        public decimal OriginalPrice { get; set; }
        public decimal FinalPrice { get; set; }
        public DateTime UsedAtUtc { get; set; }
    }
}
