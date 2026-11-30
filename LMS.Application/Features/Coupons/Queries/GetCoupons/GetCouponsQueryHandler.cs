using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Coupons;
using LMS.Application.Features.Coupons.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Coupons.Queries.GetCoupons
{
    public class GetCouponsQueryHandler
        : IRequestHandler<GetCouponsQuery, Result<PagginatedResult<CouponDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetCouponsQueryHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<PagginatedResult<CouponDto>>> Handle(
            GetCouponsQuery request,
            CancellationToken cancellationToken)
        {
            var pageNumber = request.PageNumber < 1
                ? PagginatedResult<CouponDto>.DefaultPageNumber
                : request.PageNumber;

            var pageSize = request.PageSize < 1
                ? PagginatedResult<CouponDto>.DefaultPageSize
                : Math.Min(request.PageSize, PagginatedResult<CouponDto>.MaxPageSize);

            await CouponExpirySync.DeactivateExpiredAsync(_context, cancellationToken);

            var query = _context.Coupons
                .AsNoTracking()
                .Include(c => c.SpecificPlan)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim().ToUpperInvariant();
                query = query.Where(c => c.Code.Contains(search));
            }

            if (request.DiscountType.HasValue)
            {
                query = query.Where(c => c.DiscountType == request.DiscountType.Value);
            }

            if (request.IsActive.HasValue)
            {
                query = query.Where(c => c.IsActive == request.IsActive.Value);
            }

            if (request.SpecificPlanId.HasValue)
            {
                query = query.Where(c => c.SpecificPlanId == request.SpecificPlanId.Value);
            }

            if (request.IsExpired.HasValue)
            {
                var now = DateTime.UtcNow;
                if (request.IsExpired.Value)
                {
                    query = query.Where(c => c.ExpiryDateUtc.HasValue && c.ExpiryDateUtc.Value < now);
                }
                else
                {
                    query = query.Where(c => !c.ExpiryDateUtc.HasValue || c.ExpiryDateUtc.Value >= now);
                }
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(c => c.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var dtos = items.Select(c => CouponMapper.Map(c)).ToList();

            var result = PagginatedResult<CouponDto>.Create(dtos, totalCount, pageNumber, pageSize);

            return Result<PagginatedResult<CouponDto>>.Success(
                result,
                _localizer[LocalizationKeys.Coupons.Retrieved].Value);
        }
    }
}
