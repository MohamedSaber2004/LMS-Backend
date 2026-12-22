using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Extensions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Subscriptions.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Subscriptions.Commands.SubscribeToPlan
{
    public class SubscribeToPlanCommandHandler
        : IRequestHandler<SubscribeToPlanCommand, Result<LearnerSubscriptionDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IStringLocalizer<Messages> _localizer;

        public SubscribeToPlanCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _userManager = userManager;
            _localizer = localizer;
        }

        public async Task<Result<LearnerSubscriptionDto>> Handle(
            SubscribeToPlanCommand request,
            CancellationToken cancellationToken)
        {
            var learnerId = await ActorOwnership.ResolveLearnerIdAsync(
                    _context, _currentUserService.UserId, cancellationToken)
                ?? throw new ForbiddenException(
                    LocalizationKeys.ExceptionMessages.LearnerProfileMissing, _currentUserService.UserId);

            var plan = await _context.SubscriptionPlans
                .AsNoTracking()
                .Include(item => item.Category)
                .FirstOrDefaultAsync(item => item.Id == request.PlanId && item.IsActive, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Subscriptions.PlanUnavailable);

            if (!plan.CategoryId.HasValue)
            {
                throw new BadRequestException(LocalizationKeys.Subscriptions.PlanCategoryUnavailable);
            }

            var now = DateTime.UtcNow;

            Coupon? coupon = null;
            decimal discountApplied = 0m;
            decimal finalPrice = plan.Price;

            if (!string.IsNullOrWhiteSpace(request.CouponCode))
            {
                var normalizedCode = request.CouponCode.Trim().ToUpperInvariant();
                coupon = await _context.Coupons
                    .FirstOrDefaultAsync(c => c.Code == normalizedCode, cancellationToken)
                    ?? throw new NotFoundException(LocalizationKeys.Coupons.NotFound);

                var (isValid, errorKey) = coupon.Validate(plan.Price, plan.Id, now);
                if (!isValid)
                {
                    throw new BadRequestException(errorKey ?? LocalizationKeys.Coupons.InvalidCode);
                }

                discountApplied = coupon.CalculateDiscount(plan.Price);
                finalPrice = coupon.CalculateFinalPrice(plan.Price);

                coupon.IncrementUsage();
            }

            var hadActiveSubscription = await _context.LearnerSubscriptions
                .AsNoTracking()
                .AnyAsync(item => item.LearnerId == learnerId
                    && item.Status == SubscriptionStatus.Active
                    && item.StartsAtUtc <= now
                    && item.EndsAtUtc > now,
                    cancellationToken);

            var subscription = await _context.LearnerSubscriptions
                .Include(item => item.Category)
                .Where(item => item.LearnerId == learnerId
                    && item.PlanId == plan.Id
                    && item.Status == SubscriptionStatus.Active
                    && item.EndsAtUtc > now)
                .OrderByDescending(item => item.EndsAtUtc)
                .FirstOrDefaultAsync(cancellationToken);

            var statusCode = StatusCodes.Status201Created;

            if (subscription is not null)
            {
                subscription.Extend(subscription.EndsAtUtc.AddDays(plan.DurationDays));
                statusCode = StatusCodes.Status200OK;
            }
            else
            {
                subscription = LearnerSubscription.Create(
                    learnerId,
                    plan.Id,
                    plan.CategoryId.Value,
                    now,
                    now.AddDays(plan.DurationDays));

                await _context.LearnerSubscriptions.AddAsync(subscription, cancellationToken);
            }

            if (coupon != null)
            {
                var couponUsage = CouponUsage.Create(
                    coupon.Id,
                    learnerId,
                    plan.Id,
                    discountApplied,
                    plan.Price,
                    finalPrice,
                    now);

                await _context.CouponUsages.AddAsync(couponUsage, cancellationToken);
            }

            await LMS.Application.Features.Invoices.InvoiceAutoCreator.CreateAsync(
                _context,
                learnerId,
                $"Subscription: {plan.Name} ({plan.DurationDays} days)",
                quantity: 1m,
                unitPrice: plan.Price,
                discountAmount: discountApplied,
                status: LMS.Domain.Enums.InvoiceStatus.Paid,
                notes: coupon is not null ? $"Auto-generated from subscription (Coupon: {coupon.Code})" : "Auto-generated from subscription",
                cancellationToken: cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            // Becoming active must start from a clean session state: sessions opened while unsubscribed bypass the device cap.
            if (!hadActiveSubscription)
            {
                var user = await _userManager.FindByIdAsync(_currentUserService.UserId.ToString())
                    ?? throw new UnAuthorizedException();

                user.IncrementTokenVersion();
                await _userManager.UpdateAsync(user);
                await _context.RevokeAllRefreshTokensAsync(user.Id, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
            }

            var categoryName =
                subscription.CategoryId == plan.CategoryId || !subscription.CategoryId.HasValue
                    ? plan.Category?.Name
                    : subscription.Category?.Name;

            return Result<LearnerSubscriptionDto>.Success(
                LearnerSubscriptionMapper.Map(subscription, plan, categoryName, now),
                _localizer[LocalizationKeys.Subscriptions.SubscriptionActivatedSuccess].Value,
                statusCode);
        }
    }
}
