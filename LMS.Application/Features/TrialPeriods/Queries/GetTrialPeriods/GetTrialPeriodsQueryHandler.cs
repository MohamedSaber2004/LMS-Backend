using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.TrialPeriods.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.TrialPeriods.Queries.GetTrialPeriods
{
    public class GetTrialPeriodsQueryHandler
        : IRequestHandler<GetTrialPeriodsQuery, Result<IReadOnlyCollection<TrialPeriodDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetTrialPeriodsQueryHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<IReadOnlyCollection<TrialPeriodDto>>> Handle(
            GetTrialPeriodsQuery request,
            CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;

            var periods = await _context.TrialPeriods
                .AsNoTracking()
                .OrderByDescending(period => period.StartsAtUtc)
                .ToListAsync(cancellationToken);

            var items = periods
                .Select(period => TrialPeriodMapper.Map(period, now))
                .ToList();

            return Result<IReadOnlyCollection<TrialPeriodDto>>.Success(
                items,
                _localizer[LocalizationKeys.TrialPeriods.Retrieved].Value);
        }
    }
}
