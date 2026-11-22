using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Subscriptions.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Subscriptions.Queries.GetMySubscriptions
{
    public class GetMySubscriptionsQueryHandler
        : IRequestHandler<GetMySubscriptionsQuery, Result<IReadOnlyCollection<LearnerSubscriptionDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetMySubscriptionsQueryHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<IReadOnlyCollection<LearnerSubscriptionDto>>> Handle(
            GetMySubscriptionsQuery request,
            CancellationToken cancellationToken)
        {
            var learnerId = await ActorOwnership.ResolveLearnerIdAsync(
                    _context, _currentUserService.UserId, cancellationToken)
                ?? throw new ForbiddenException(
                    LocalizationKeys.ExceptionMessages.LearnerProfileMissing, _currentUserService.UserId);

            var subscriptions = await _context.LearnerSubscriptions
                .AsNoTracking()
                .Include(subscription => subscription.Category)
                .Include(subscription => subscription.Plan)
                    .ThenInclude(plan => plan.Category)
                .Where(subscription => subscription.LearnerId == learnerId)
                .OrderByDescending(subscription => subscription.CreatedAt)
                .ToListAsync(cancellationToken);

            var now = DateTime.UtcNow;

            var items = subscriptions
                .Select(subscription => LearnerSubscriptionMapper.Map(
                    subscription,
                    subscription.Plan!,
                    subscription.CategoryId.HasValue
                        ? subscription.Category?.Name
                        : subscription.Plan!.Category?.Name,
                    now))
                .ToArray();

            return Result<IReadOnlyCollection<LearnerSubscriptionDto>>.Success(
                items,
                _localizer[LocalizationKeys.Subscriptions.MySubscriptionsRetrieved].Value);
        }
    }
}
