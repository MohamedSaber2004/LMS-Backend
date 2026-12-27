using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Packages.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Packages.Queries.GetPackageTiers
{
    public class GetPackageTiersQuery : IRequest<Result<IReadOnlyCollection<PackageTierDto>>>
    {
    }

    public class GetPackageTiersQueryHandler : IRequestHandler<GetPackageTiersQuery, Result<IReadOnlyCollection<PackageTierDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetPackageTiersQueryHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<IReadOnlyCollection<PackageTierDto>>> Handle(
            GetPackageTiersQuery request,
            CancellationToken cancellationToken)
        {
            var tiers = await _context.PackageTiers
                .AsNoTracking()
                .OrderBy(t => t.TotalHours)
                .ToListAsync(cancellationToken);

            var tierIds = tiers.Select(t => t.Id).ToList();
            var instructorCounts = await _context.PackageTierInstructors
                .AsNoTracking()
                .Where(pti => tierIds.Contains(pti.PackageTierId))
                .GroupBy(pti => pti.PackageTierId)
                .Select(g => new { TierId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.TierId, x => x.Count, cancellationToken);

            var items = tiers.Select(t =>
            {
                var dto = PackageTierMapper.ToDto(t);
                dto.AssignedInstructorsCount = instructorCounts.TryGetValue(t.Id, out var count) ? count : 0;
                return dto;
            }).ToList();

            return Result<IReadOnlyCollection<PackageTierDto>>.Success(
                items,
                _localizer[LocalizationKeys.Packages.TiersRetrieved].Value);
        }
    }
}
