using LMS.Domain.Entities;
using LMS.Domain.Enums;
using Xunit;

namespace LMS.UnitTests
{
    public class CouponDomainTests
    {
        [Fact]
        public void Create_InitializesCorrectly_AndTrimsCodeToUpper()
        {
            var coupon = Coupon.Create(
                code: "  save20  ",
                discountType: DiscountType.Percentage,
                discountValue: 20m,
                expiryDateUtc: DateTime.UtcNow.AddDays(7),
                maxUsageCount: 50,
                specificPlanId: null,
                minPlanPrice: 10m,
                createdByUserId: Guid.NewGuid(),
                isActive: true
            );

            Assert.Equal("SAVE20", coupon.Code);
            Assert.Equal(DiscountType.Percentage, coupon.DiscountType);
            Assert.Equal(20m, coupon.DiscountValue);
            Assert.True(coupon.IsActive);
            Assert.Equal(0, coupon.UsedCount);
            Assert.Equal(50, coupon.MaxUsageCount);
            Assert.Equal(10m, coupon.MinPlanPrice);
        }

        [Theory]
        [InlineData(100, 20, 20, 80)]
        [InlineData(50, 10, 5, 45)]
        [InlineData(33.33, 15, 4.9995, 28.3305)]
        [InlineData(100, 100, 100, 0)]
        [InlineData(100, 150, 100, 0)] // capped at plan price
        public void CalculateDiscount_Percentage_CalculatesCorrectly(
            decimal planPrice, decimal discountValue, decimal expectedDiscount, decimal expectedFinalPrice)
        {
            var coupon = Coupon.Create("TEST", DiscountType.Percentage, discountValue);

            var discount = coupon.CalculateDiscount(planPrice);
            var finalPrice = coupon.CalculateFinalPrice(planPrice);

            Assert.Equal(expectedDiscount, discount);
            Assert.Equal(expectedFinalPrice, finalPrice);
        }

        [Theory]
        [InlineData(100, 25, 25, 75)]
        [InlineData(50, 50, 50, 0)]
        [InlineData(30, 50, 30, 0)] // fixed discount capped at plan price
        [InlineData(100, 0, 0, 100)]
        public void CalculateDiscount_FixedAmount_CalculatesCorrectly(
            decimal planPrice, decimal discountValue, decimal expectedDiscount, decimal expectedFinalPrice)
        {
            var coupon = Coupon.Create("TEST", DiscountType.FixedAmount, discountValue);

            var discount = coupon.CalculateDiscount(planPrice);
            var finalPrice = coupon.CalculateFinalPrice(planPrice);

            Assert.Equal(expectedDiscount, discount);
            Assert.Equal(expectedFinalPrice, finalPrice);
        }

        [Fact]
        public void CalculateDiscount_ZeroOrNegativePlanPrice_ReturnsZero()
        {
            var coupon = Coupon.Create("TEST", DiscountType.Percentage, 20m);

            Assert.Equal(0m, coupon.CalculateDiscount(0m));
            Assert.Equal(0m, coupon.CalculateDiscount(-50m));
            Assert.Equal(0m, coupon.CalculateFinalPrice(0m));
            Assert.Equal(0m, coupon.CalculateFinalPrice(-50m));
        }

        [Fact]
        public void Validate_InactiveCoupon_ReturnsFalseWithInactiveError()
        {
            var coupon = Coupon.Create("INACTIVE", DiscountType.Percentage, 10m, isActive: false);

            var (isValid, errorKey) = coupon.Validate(planPrice: 100m);

            Assert.False(isValid);
            Assert.Equal("Coupons.Inactive", errorKey);
        }

        [Fact]
        public void Validate_ExpiredCoupon_ReturnsFalseWithExpiredError()
        {
            var now = DateTime.UtcNow;
            var expiredCoupon = Coupon.Create("EXPIRED", DiscountType.Percentage, 10m, expiryDateUtc: now.AddDays(-1));

            var (isValid, errorKey) = expiredCoupon.Validate(planPrice: 100m, utcNow: now);

            Assert.False(isValid);
            Assert.Equal("Coupons.Expired", errorKey);
        }

        [Fact]
        public void DeactivateIfExpired_ExpiredActiveCoupon_BecomesInactive()
        {
            var now = DateTime.UtcNow;
            var coupon = Coupon.Create("EXPIRED", DiscountType.Percentage, 10m, expiryDateUtc: now.AddDays(-1));

            var deactivated = coupon.DeactivateIfExpired(now);

            Assert.True(deactivated);
            Assert.False(coupon.IsActive);
        }

        [Fact]
        public void DeactivateIfExpired_NonExpiredCoupon_StaysActive()
        {
            var now = DateTime.UtcNow;
            var coupon = Coupon.Create("VALID", DiscountType.Percentage, 10m, expiryDateUtc: now.AddDays(1));

            Assert.False(coupon.DeactivateIfExpired(now));
            Assert.True(coupon.IsActive);
        }

        [Fact]
        public void DeactivateIfExpired_NoExpiryDate_StaysActive()
        {
            var coupon = Coupon.Create("FOREVER", DiscountType.Percentage, 10m);

            Assert.False(coupon.DeactivateIfExpired(DateTime.UtcNow.AddYears(10)));
            Assert.True(coupon.IsActive);
        }

        [Fact]
        public void DeactivateIfExpired_AlreadyInactive_ReturnsFalse()
        {
            var now = DateTime.UtcNow;
            var coupon = Coupon.Create("OFF", DiscountType.Percentage, 10m, expiryDateUtc: now.AddDays(-1), isActive: false);

            Assert.False(coupon.DeactivateIfExpired(now));
            Assert.False(coupon.IsActive);
        }

        [Fact]
        public void Validate_NonExpiredCoupon_ReturnsTrue()
        {
            var now = DateTime.UtcNow;
            var validCoupon = Coupon.Create("VALID", DiscountType.Percentage, 10m, expiryDateUtc: now.AddDays(1));

            var (isValid, errorKey) = validCoupon.Validate(planPrice: 100m, utcNow: now);

            Assert.True(isValid);
            Assert.Null(errorKey);
        }

        [Fact]
        public void Validate_MaxUsageReached_ReturnsFalseWithMaxUsageError()
        {
            var coupon = Coupon.Create("MAXUSE", DiscountType.Percentage, 10m, maxUsageCount: 2);

            coupon.IncrementUsage();
            Assert.True(coupon.Validate(planPrice: 100m).IsValid);

            coupon.IncrementUsage(); // UsedCount is now 2
            var (isValid, errorKey) = coupon.Validate(planPrice: 100m);

            Assert.False(isValid);
            Assert.Equal("Coupons.MaxUsageReached", errorKey);
        }

        [Fact]
        public void Validate_SpecificPlanConstraint_ValidatesCorrectly()
        {
            var planA = Guid.NewGuid();
            var planB = Guid.NewGuid();

            var coupon = Coupon.Create("PLANAONLY", DiscountType.FixedAmount, 15m, specificPlanId: planA);

            // Plan A matches
            var (isValidA, _) = coupon.Validate(planPrice: 50m, planId: planA);
            Assert.True(isValidA);

            // Plan B does not match
            var (isValidB, errorKeyB) = coupon.Validate(planPrice: 50m, planId: planB);
            Assert.False(isValidB);
            Assert.Equal("Coupons.NotApplicableToPlan", errorKeyB);
        }

        [Fact]
        public void Validate_MinPlanPriceConstraint_ValidatesCorrectly()
        {
            var coupon = Coupon.Create("MIN50", DiscountType.Percentage, 20m, minPlanPrice: 50m);

            // Price above minimum
            Assert.True(coupon.Validate(planPrice: 60m).IsValid);

            // Price exactly minimum
            Assert.True(coupon.Validate(planPrice: 50m).IsValid);

            // Price below minimum
            var (isValidBelow, errorKeyBelow) = coupon.Validate(planPrice: 49.99m);
            Assert.False(isValidBelow);
            Assert.Equal("Coupons.MinPriceNotMet", errorKeyBelow);
        }

        [Fact]
        public void Apply_ValidCoupon_IncrementsUsageAndCalculatesPrices()
        {
            var coupon = Coupon.Create("APPLY20", DiscountType.Percentage, 20m, maxUsageCount: 5);

            var (discount, finalPrice) = coupon.Apply(planPrice: 100m);

            Assert.Equal(20m, discount);
            Assert.Equal(80m, finalPrice);
            Assert.Equal(1, coupon.UsedCount);
        }

        [Fact]
        public void Apply_InvalidCoupon_ThrowsInvalidOperationException()
        {
            var coupon = Coupon.Create("INACTIVE", DiscountType.Percentage, 20m, isActive: false);

            Assert.Throws<InvalidOperationException>(() => coupon.Apply(planPrice: 100m));
            Assert.Equal(0, coupon.UsedCount);
        }
    }
}
