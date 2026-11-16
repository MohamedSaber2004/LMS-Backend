using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Subscriptions.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Subscriptions.Commands.Admin.UpdateSubscriptionPlan
{
    public class UpdateSubscriptionPlanCommandHandler
        : IRequestHandler<UpdateSubscriptionPlanCommand, Result<SubscriptionPlanDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public UpdateSubscriptionPlanCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<SubscriptionPlanDto>> Handle(
            UpdateSubscriptionPlanCommand request,
            CancellationToken cancellationToken)
        {
            var plan = await _context.SubscriptionPlans
                .FirstOrDefaultAsync(item => item.Id == request.Id, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Subscriptions.PlanNotFound);

            plan.Update(
                request.Name.Trim(),
                request.CategoryId,
                request.Description?.Trim(),
                request.Price,
                request.DurationDays,
                request.IncludesBooks,
                request.IncludesQuizzes,
                request.IncludesAiAgent,
                request.DeviceLimit);
            plan.SetActiveState(request.IsActive, _currentUserService.UserId.ToString());

            await _context.SaveChangesAsync(cancellationToken);

            var categoryName = await _context.CourseCategories
                .AsNoTracking()
                .Where(category => category.Id == plan.CategoryId)
                .Select(category => category.Name)
                .FirstOrDefaultAsync(cancellationToken);

            return Result<SubscriptionPlanDto>.Success(
                SubscriptionPlanMapper.Map(plan, categoryName),
                _localizer[LocalizationKeys.Subscriptions.PlanUpdatedSuccess].Value);
        }
    }
}
