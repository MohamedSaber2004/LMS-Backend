using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Home.Commands.UpdateLearnerBudget
{
    public class UpdateLearnerBudgetCommandHandler
        : IRequestHandler<UpdateLearnerBudgetCommand, Result<decimal>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public UpdateLearnerBudgetCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<decimal>> Handle(
            UpdateLearnerBudgetCommand request,
            CancellationToken cancellationToken)
        {
            var learner = await _context.Learners
                .FirstOrDefaultAsync(
                    item => item.UserId == _currentUserService.UserId,
                    cancellationToken)
                ?? throw new ForbiddenException(
                    LocalizationKeys.ExceptionMessages.LearnerProfileMissing,
                    _currentUserService.UserId);

            learner.UpdateHourlyRate(request.MaxPrice);

            await _context.SaveChangesAsync(cancellationToken);

            return Result<decimal>.Success(
                request.MaxPrice,
                _localizer[LocalizationKeys.Home.BudgetUpdated].Value);
        }
    }
}
