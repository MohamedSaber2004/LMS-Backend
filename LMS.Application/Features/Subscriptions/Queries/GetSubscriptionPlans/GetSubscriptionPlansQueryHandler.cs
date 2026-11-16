using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Subscriptions.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Subscriptions.Queries.GetSubscriptionPlans
{
    public class GetSubscriptionPlansQueryHandler
        : IRequestHandler<GetSubscriptionPlansQuery, Result<IReadOnlyCollection<SubscriptionPlanDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetSubscriptionPlansQueryHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<IReadOnlyCollection<SubscriptionPlanDto>>> Handle(
            GetSubscriptionPlansQuery request,
            CancellationToken cancellationToken)
        {
            var plans = await _context.SubscriptionPlans
                .AsNoTracking()
                .Include(plan => plan.Category)
                .OrderByDescending(plan => plan.CreatedAt)
                .ToListAsync(cancellationToken);

            var items = plans
                .Select(plan => SubscriptionPlanMapper.Map(plan, plan.Category?.Name))
                .ToArray();

            return Result<IReadOnlyCollection<SubscriptionPlanDto>>.Success(
                items,
                _localizer[LocalizationKeys.Subscriptions.PlansRetrieved].Value);
        }
    }
}
