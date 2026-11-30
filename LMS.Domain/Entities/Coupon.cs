using LMS.Domain.Common;
using LMS.Domain.Enums;

namespace LMS.Domain.Entities
{
    public class Coupon : BaseEntity<Guid>
    {
        public string Code { get; private set; } = string.Empty;

        public DiscountType DiscountType { get; private set; }

        public decimal DiscountValue { get; private set; }

        public DateTime? ExpiryDateUtc { get; private set; }

        public int? MaxUsageCount { get; private set; }

        public int UsedCount { get; private set; }

        public Guid? SpecificPlanId { get; private set; }
        public virtual SubscriptionPlan? SpecificPlan { get; private set; }

        public decimal? MinPlanPrice { get; private set; }

        public Guid? CreatedByUserId { get; private set; }
        public virtual ApplicationUser? CreatedByUser { get; private set; }

        public virtual ICollection<CouponUsage> Usages { get; private set; } = new List<CouponUsage>();

        private bool _initialIsActive = true;

        private Coupon()
        {
        }

        public static Coupon Create(
            string code,
            DiscountType discountType,
            decimal discountValue,
            DateTime? expiryDateUtc = null,
            int? maxUsageCount = null,
            Guid? specificPlanId = null,
            decimal? minPlanPrice = null,
            Guid? createdByUserId = null,
            bool isActive = true)
        {
            var coupon = new Coupon
            {
                Code = code.Trim().ToUpperInvariant(),
                DiscountType = discountType,
                DiscountValue = discountValue,
                ExpiryDateUtc = expiryDateUtc,
                MaxUsageCount = maxUsageCount,
                UsedCount = 0,
                SpecificPlanId = specificPlanId,
                MinPlanPrice = minPlanPrice,
                CreatedByUserId = createdByUserId,
                _initialIsActive = isActive
            };

            if (!isActive)
            {
                coupon.SetActiveState(false, "System");
            }

            return coupon;
        }

        public override void MarkAsCreated(string createdBy, DateTime? createdAt = null)
        {
            var wasActive = _initialIsActive;
            base.MarkAsCreated(createdBy, createdAt);
            if (!wasActive)
            {
                SetActiveState(false, createdBy);
            }
        }

        public void Update(
            string code,
            DiscountType discountType,
            decimal discountValue,
            DateTime? expiryDateUtc,
            int? maxUsageCount,
            bool isActive,
            Guid? specificPlanId = null,
            decimal? minPlanPrice = null,
            string? updatedBy = null)
        {
            Code = code.Trim().ToUpperInvariant();
            DiscountType = discountType;
            DiscountValue = discountValue;
            ExpiryDateUtc = expiryDateUtc;
            MaxUsageCount = maxUsageCount;
            SpecificPlanId = specificPlanId;
            MinPlanPrice = minPlanPrice;
            _initialIsActive = isActive;
            SetActiveState(isActive, updatedBy ?? "System");
        }

        public void SetActive(bool isActive, string? updatedBy = null)
        {
            _initialIsActive = isActive;
            SetActiveState(isActive, updatedBy ?? "System");
        }

        public bool DeactivateIfExpired(DateTime? utcNow = null)
        {
            var now = utcNow ?? AppNow;

            if (!IsActive || !ExpiryDateUtc.HasValue || now <= ExpiryDateUtc.Value)
            {
                return false;
            }

            SetActive(false, "System");
            return true;
        }

        public (bool IsValid, string? ErrorKey) Validate(decimal planPrice, Guid? planId = null, DateTime? utcNow = null)
        {
            var now = utcNow ?? DateTime.UtcNow;

            if (!IsActive)
            {
                return (false, "Coupons.Inactive");
            }

            if (ExpiryDateUtc.HasValue && now > ExpiryDateUtc.Value)
            {
                return (false, "Coupons.Expired");
            }

            if (MaxUsageCount.HasValue && UsedCount >= MaxUsageCount.Value)
            {
                return (false, "Coupons.MaxUsageReached");
            }

            if (SpecificPlanId.HasValue && planId.HasValue && SpecificPlanId.Value != planId.Value)
            {
                return (false, "Coupons.NotApplicableToPlan");
            }

            if (MinPlanPrice.HasValue && planPrice < MinPlanPrice.Value)
            {
                return (false, "Coupons.MinPriceNotMet");
            }

            return (true, null);
        }

        public decimal CalculateDiscount(decimal planPrice)
        {
            if (planPrice <= 0)
            {
                return 0m;
            }

            decimal discount = DiscountType switch
            {
                DiscountType.Percentage => planPrice * (DiscountValue / 100m),
                DiscountType.FixedAmount => DiscountValue,
                _ => 0m
            };

            if (discount > planPrice)
            {
                discount = planPrice;
            }

            return Math.Max(0m, discount);
        }

        public decimal CalculateFinalPrice(decimal planPrice)
        {
            var discount = CalculateDiscount(planPrice);
            return Math.Max(0m, planPrice - discount);
        }

        public (decimal DiscountApplied, decimal FinalPrice) Apply(decimal planPrice, Guid? planId = null, DateTime? utcNow = null)
        {
            var (isValid, errorKey) = Validate(planPrice, planId, utcNow);
            if (!isValid)
            {
                throw new InvalidOperationException(errorKey ?? "Coupon is not valid.");
            }

            var discount = CalculateDiscount(planPrice);
            var finalPrice = CalculateFinalPrice(planPrice);
            UsedCount++;

            return (discount, finalPrice);
        }

        public void IncrementUsage()
        {
            UsedCount++;
        }
    }
}
