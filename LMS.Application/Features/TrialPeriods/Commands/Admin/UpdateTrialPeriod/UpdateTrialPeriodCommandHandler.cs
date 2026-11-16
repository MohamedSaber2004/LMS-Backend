using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.TrialPeriods.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.TrialPeriods.Commands.Admin.UpdateTrialPeriod
{
    public class UpdateTrialPeriodCommandHandler
        : IRequestHandler<UpdateTrialPeriodCommand, Result<TrialPeriodDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public UpdateTrialPeriodCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<TrialPeriodDto>> Handle(
            UpdateTrialPeriodCommand request,
            CancellationToken cancellationToken)
        {
            var period = await _context.TrialPeriods
                .FirstOrDefaultAsync(item => item.Id == request.Id, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.TrialPeriods.NotFound);

            period.Update(
                request.Name.Trim(),
                DateTimeHelper.EnsureUtc(request.StartsAtUtc),
                DateTimeHelper.EnsureUtc(request.EndsAtUtc),
                request.SessionsPerLearner);
            period.SetActiveState(request.IsActive, _currentUserService.UserId.ToString());

            await _context.SaveChangesAsync(cancellationToken);

            return Result<TrialPeriodDto>.Success(
                TrialPeriodMapper.Map(period, DateTime.UtcNow),
                _localizer[LocalizationKeys.TrialPeriods.UpdatedSuccess].Value);
        }
    }
}
