using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class CouponUsage : BaseEntity<Guid>
    {
        public Guid CouponId { get; private set; }
        public virtual Coupon Coupon { get; private set; } = null!;

        public Guid LearnerId { get; private set; }
        public virtual Learner Learner { get; private set; } = null!;

        public Guid PlanId { get; private set; }
        public virtual SubscriptionPlan Plan { get; private set; } = null!;

        public decimal DiscountApplied { get; private set; }

        public decimal OriginalPrice { get; private set; }

        public decimal FinalPrice { get; private set; }

        public DateTime UsedAtUtc { get; private set; }

        private CouponUsage()
        {
        }

        public static CouponUsage Create(
            Guid couponId,
            Guid learnerId,
            Guid planId,
            decimal discountApplied,
            decimal originalPrice,
            decimal finalPrice,
            DateTime? usedAtUtc = null)
        {
            return new CouponUsage
            {
                CouponId = couponId,
                LearnerId = learnerId,
                PlanId = planId,
                DiscountApplied = discountApplied,
                OriginalPrice = originalPrice,
                FinalPrice = finalPrice,
                UsedAtUtc = usedAtUtc ?? DateTime.UtcNow
            };
        }
    }
}
