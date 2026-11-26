namespace LMS.Application.Features.Coupons.DTOs
{
    public class CouponDetailsDto : CouponDto
    {
        public Guid? CreatedByUserId { get; set; }
        public string? CreatedByUserName { get; set; }
        public IReadOnlyCollection<CouponUsageDto> Usages { get; set; } = Array.Empty<CouponUsageDto>();
    }
}
