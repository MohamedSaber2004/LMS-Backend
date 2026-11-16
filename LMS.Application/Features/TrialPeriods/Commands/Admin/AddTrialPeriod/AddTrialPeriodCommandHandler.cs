using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.TrialPeriods.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.TrialPeriods.Commands.Admin.AddTrialPeriod
{
    public class AddTrialPeriodCommandHandler
        : IRequestHandler<AddTrialPeriodCommand, Result<TrialPeriodDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public AddTrialPeriodCommandHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<TrialPeriodDto>> Handle(
            AddTrialPeriodCommand request,
            CancellationToken cancellationToken)
        {
            var period = TrialPeriod.Create(
                request.Name.Trim(),
                DateTimeHelper.EnsureUtc(request.StartsAtUtc),
                DateTimeHelper.EnsureUtc(request.EndsAtUtc),
                request.SessionsPerLearner);

            await _context.TrialPeriods.AddAsync(period, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<TrialPeriodDto>.Success(
                TrialPeriodMapper.Map(period, DateTime.UtcNow),
                _localizer[LocalizationKeys.TrialPeriods.CreatedSuccess].Value,
                StatusCodes.Status201Created);
        }
    }
}
