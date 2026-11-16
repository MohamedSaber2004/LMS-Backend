using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Packages.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Packages.Queries.GetPackageCatalog
{
    public class GetPackageCatalogQuery : IRequest<Result<IReadOnlyCollection<PackageCatalogItemDto>>>
    {
    }

    public class GetPackageCatalogQueryHandler : IRequestHandler<GetPackageCatalogQuery, Result<IReadOnlyCollection<PackageCatalogItemDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetPackageCatalogQueryHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<IReadOnlyCollection<PackageCatalogItemDto>>> Handle(
            GetPackageCatalogQuery request,
            CancellationToken cancellationToken)
        {
            var tiers = await _context.PackageTiers
                .AsNoTracking()
                .OrderBy(t => t.TotalHours)
                .ToListAsync(cancellationToken);

            if (tiers.Count == 0)
            {
                throw new NotFoundException(LocalizationKeys.Packages.TiersUnavailable);
            }

            var packages = tiers
                .Select(t => new PackageCatalogItemDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Type = t.Type,
                    TotalHours = t.TotalHours,
                    TotalFullSessions = t.TotalFullSessions,
                    TotalHalfSessions = t.TotalHalfSessions,
                    PricePerHour = t.PricePerHour,
                    TotalPrice = t.TotalPrice,
                    Description = t.Description
                })
                .ToList();

            return Result<IReadOnlyCollection<PackageCatalogItemDto>>.Success(
                packages,
                _localizer[LocalizationKeys.Packages.CatalogRetrieved].Value);
        }
    }
}

