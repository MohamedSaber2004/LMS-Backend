using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Coupons.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Coupons.Commands.UpdateCoupon
{
    public class UpdateCouponCommandHandler
        : IRequestHandler<UpdateCouponCommand, Result<CouponDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public UpdateCouponCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<CouponDto>> Handle(
            UpdateCouponCommand request,
            CancellationToken cancellationToken)
        {
            var coupon = await _context.Coupons
                .FirstOrDefaultAsync(item => item.Id == request.Id, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Coupons.NotFound);

            coupon.Update(
                request.Code,
                request.DiscountType,
                request.DiscountValue,
                request.ExpiryDateUtc,
                request.MaxUsageCount,
                request.IsActive,
                request.SpecificPlanId,
                request.MinPlanPrice,
                _currentUserService.UserId.ToString());

            await _context.SaveChangesAsync(cancellationToken);

            string? planName = null;
            if (coupon.SpecificPlanId.HasValue)
            {
                planName = await _context.SubscriptionPlans
                    .AsNoTracking()
                    .Where(p => p.Id == coupon.SpecificPlanId.Value)
                    .Select(p => p.Name)
                    .FirstOrDefaultAsync(cancellationToken);
            }

            return Result<CouponDto>.Success(
                CouponMapper.Map(coupon, planName),
                _localizer[LocalizationKeys.Coupons.Updated].Value);
        }
    }
}
