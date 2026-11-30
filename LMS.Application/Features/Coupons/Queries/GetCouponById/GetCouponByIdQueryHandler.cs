using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Coupons;
using LMS.Application.Features.Coupons.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Coupons.Queries.GetCouponById
{
    public class GetCouponByIdQueryHandler
        : IRequestHandler<GetCouponByIdQuery, Result<CouponDetailsDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetCouponByIdQueryHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<CouponDetailsDto>> Handle(
            GetCouponByIdQuery request,
            CancellationToken cancellationToken)
        {
            await CouponExpirySync.DeactivateExpiredAsync(_context, cancellationToken);

            var coupon = await _context.Coupons
                .AsNoTracking()
                .Include(c => c.SpecificPlan)
                .Include(c => c.CreatedByUser)
                .Include(c => c.Usages)
                    .ThenInclude(u => u.Learner)
                        .ThenInclude(l => l.User)
                .Include(c => c.Usages)
                    .ThenInclude(u => u.Plan)
                .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Coupons.NotFound);

            var usages = coupon.Usages
                .OrderByDescending(u => u.UsedAtUtc)
                .Select(CouponMapper.MapUsage)
                .ToList();

            var details = CouponMapper.MapDetails(
                coupon,
                coupon.SpecificPlan?.Name,
                coupon.CreatedByUser?.FullName,
                usages);

            return Result<CouponDetailsDto>.Success(
                details,
                _localizer[LocalizationKeys.Coupons.Retrieved].Value);
        }
    }
}
