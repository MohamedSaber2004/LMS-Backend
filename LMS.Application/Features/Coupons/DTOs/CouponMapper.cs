using LMS.Domain.Entities;

namespace LMS.Application.Features.Coupons.DTOs
{
    public static class CouponMapper
    {
        public static CouponDto Map(Coupon coupon, string? specificPlanName = null)
        {
            return new CouponDto
            {
                Id = coupon.Id,
                Code = coupon.Code,
                DiscountType = coupon.DiscountType,
                DiscountValue = coupon.DiscountValue,
                ExpiryDateUtc = coupon.ExpiryDateUtc,
                MaxUsageCount = coupon.MaxUsageCount,
                UsedCount = coupon.UsedCount,
                SpecificPlanId = coupon.SpecificPlanId,
                SpecificPlanName = specificPlanName ?? coupon.SpecificPlan?.Name,
                MinPlanPrice = coupon.MinPlanPrice,
                IsActive = coupon.IsActive,
                CreatedAt = coupon.CreatedAt
            };
        }

        public static CouponDetailsDto MapDetails(
            Coupon coupon,
            string? specificPlanName = null,
            string? createdByUserName = null,
            IReadOnlyCollection<CouponUsageDto>? usages = null)
        {
            var dto = Map(coupon, specificPlanName);
            return new CouponDetailsDto
            {
                Id = dto.Id,
                Code = dto.Code,
                DiscountType = dto.DiscountType,
                DiscountValue = dto.DiscountValue,
                ExpiryDateUtc = dto.ExpiryDateUtc,
                MaxUsageCount = dto.MaxUsageCount,
                UsedCount = dto.UsedCount,
                SpecificPlanId = dto.SpecificPlanId,
                SpecificPlanName = dto.SpecificPlanName,
                MinPlanPrice = dto.MinPlanPrice,
                IsActive = dto.IsActive,
                CreatedAt = dto.CreatedAt,
                CreatedByUserId = coupon.CreatedByUserId,
                CreatedByUserName = createdByUserName ?? coupon.CreatedByUser?.FullName ?? coupon.CreatedByUser?.UserName,
                Usages = usages ?? (coupon.Usages?.Select(MapUsage).ToList() ?? new List<CouponUsageDto>())
            };
        }

        public static CouponUsageDto MapUsage(CouponUsage usage)
        {
            return new CouponUsageDto
            {
                Id = usage.Id,
                CouponId = usage.CouponId,
                LearnerId = usage.LearnerId,
                LearnerName = usage.Learner?.User?.FullName,
                LearnerEmail = usage.Learner?.User?.Email,
                PlanId = usage.PlanId,
                PlanName = usage.Plan?.Name,
                DiscountApplied = usage.DiscountApplied,
                OriginalPrice = usage.OriginalPrice,
                FinalPrice = usage.FinalPrice,
                UsedAtUtc = usage.UsedAtUtc
            };
        }
    }
}
