using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Subscriptions.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Subscriptions.Queries.ValidateCoupon
{
    public class ValidateCouponQueryHandler : IRequestHandler<ValidateCouponQuery, Result<CouponValidationResultDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public ValidateCouponQueryHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<CouponValidationResultDto>> Handle(
            ValidateCouponQuery request,
            CancellationToken cancellationToken)
        {
            var plan = await _context.SubscriptionPlans
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == request.PlanId && p.IsActive, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Subscriptions.PlanUnavailable);

            var normalizedCode = request.CouponCode?.Trim().ToUpperInvariant() ?? string.Empty;

            var coupon = await _context.Coupons
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Code == normalizedCode, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Coupons.NotFound);

            var now = DateTime.UtcNow;
            var (isValid, errorKey) = coupon.Validate(plan.Price, plan.Id, now);
            if (!isValid)
            {
                throw new BadRequestException(errorKey ?? LocalizationKeys.Coupons.InvalidCode);
            }

            var discount = coupon.CalculateDiscount(plan.Price);
            var finalPrice = coupon.CalculateFinalPrice(plan.Price);

            var dto = new CouponValidationResultDto
            {
                CouponCode = coupon.Code,
                DiscountType = coupon.DiscountType,
                DiscountValue = coupon.DiscountValue,
                OriginalPrice = plan.Price,
                Discount = discount,
                DiscountAmount = discount,
                FinalPrice = finalPrice,
                IsValid = true,
                Message = _localizer[LocalizationKeys.Coupons.ValidatedSuccess].Value
            };

            return Result<CouponValidationResultDto>.Success(
                dto,
                _localizer[LocalizationKeys.Coupons.ValidatedSuccess].Value,
                StatusCodes.Status200OK);
        }
    }
}
