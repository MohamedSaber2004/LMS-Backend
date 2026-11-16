using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Subscriptions.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Subscriptions.Commands.Admin.AddSubscriptionPlan
{
    public class AddSubscriptionPlanCommandHandler
        : IRequestHandler<AddSubscriptionPlanCommand, Result<SubscriptionPlanDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public AddSubscriptionPlanCommandHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<SubscriptionPlanDto>> Handle(
            AddSubscriptionPlanCommand request,
            CancellationToken cancellationToken)
        {
            var plan = SubscriptionPlan.Create(
                request.Name.Trim(),
                request.CategoryId,
                request.Description?.Trim(),
                request.Price,
                request.DurationDays,
                request.IncludesBooks,
                request.IncludesQuizzes,
                request.IncludesAiAgent,
                request.DeviceLimit);

            await _context.SubscriptionPlans.AddAsync(plan, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            var categoryName = await _context.CourseCategories
                .AsNoTracking()
                .Where(category => category.Id == plan.CategoryId)
                .Select(category => category.Name)
                .FirstOrDefaultAsync(cancellationToken);

            return Result<SubscriptionPlanDto>.Success(
                SubscriptionPlanMapper.Map(plan, categoryName),
                _localizer[LocalizationKeys.Subscriptions.PlanCreatedSuccess].Value,
                StatusCodes.Status201Created);
        }
    }
}
