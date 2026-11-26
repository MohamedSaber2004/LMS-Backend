using LMS.API.Services;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Coupons.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Coupons.Commands.CreateCoupon
{
    public class CreateCouponCommandHandler
        : IRequestHandler<CreateCouponCommand, Result<CouponDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public CreateCouponCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<CouponDto>> Handle(
            CreateCouponCommand request,
            CancellationToken cancellationToken)
        {
            var coupon = Coupon.Create(
                request.Code,
                request.DiscountType,
                request.DiscountValue,
                request.ExpiryDateUtc,
                request.MaxUsageCount,
                request.SpecificPlanId,
                request.MinPlanPrice,
                _currentUserService.UserId == Guid.Empty ? null : _currentUserService.UserId,
                request.IsActive);

            coupon.MarkAsCreated(_currentUserService.UserId.ToString());

            await _context.Coupons.AddAsync(coupon, cancellationToken);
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
                _localizer[LocalizationKeys.Coupons.Created].Value,
                StatusCodes.Status201Created);
        }
    }
}
