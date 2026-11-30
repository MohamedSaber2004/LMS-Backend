using LMS.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Coupons
{
    public static class CouponExpirySync
    {
        public static async Task DeactivateExpiredAsync(
            ILmsDbContext context,
            CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;

            var expiredCoupons = await context.Coupons
                .Where(c => c.IsActive && c.ExpiryDateUtc.HasValue && c.ExpiryDateUtc.Value < now)
                .ToListAsync(cancellationToken);

            if (expiredCoupons.Count == 0)
            {
                return;
            }

            foreach (var coupon in expiredCoupons)
            {
                coupon.DeactivateIfExpired(now);
            }

            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
