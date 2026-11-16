using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Subscriptions.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Subscriptions.Queries.GetActiveSubscriptionPlans
{
    public class GetActiveSubscriptionPlansQueryHandler
        : IRequestHandler<GetActiveSubscriptionPlansQuery, Result<IReadOnlyCollection<SubscriptionPlanDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetActiveSubscriptionPlansQueryHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<IReadOnlyCollection<SubscriptionPlanDto>>> Handle(
            GetActiveSubscriptionPlansQuery request,
            CancellationToken cancellationToken)
        {
            var plans = await _context.SubscriptionPlans
                .AsNoTracking()
                .Include(plan => plan.Category)
                .Where(plan => plan.IsActive)
                .OrderBy(plan => plan.Price)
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
