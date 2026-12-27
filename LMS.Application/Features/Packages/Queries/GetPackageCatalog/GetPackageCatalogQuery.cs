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

            var tierIds = tiers.Select(t => t.Id).ToList();
            var instructorsByTier = await _context.PackageTierInstructors
                .AsNoTracking()
                .Where(pti => tierIds.Contains(pti.PackageTierId))
                .Select(pti => new
                {
                    pti.PackageTierId,
                    Instructor = new PackageCatalogInstructorDto
                    {
                        InstructorId = pti.InstructorId,
                        FullName = pti.Instructor.User != null ? pti.Instructor.User.FullName : string.Empty,
                        ProfileImageUrl = pti.Instructor.User != null ? pti.Instructor.User.ProfilePictureUrl : null
                    }
                })
                .GroupBy(pti => pti.PackageTierId)
                .ToDictionaryAsync(g => g.Key, g => g.Select(x => x.Instructor).ToList(), cancellationToken);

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
                    Description = t.Description,
                    AssignedInstructorsCount = instructorsByTier.TryGetValue(t.Id, out var list) ? list.Count : 0,
                    Instructors = instructorsByTier.TryGetValue(t.Id, out var instructors) ? instructors : new List<PackageCatalogInstructorDto>()
                })
                .ToList();

            return Result<IReadOnlyCollection<PackageCatalogItemDto>>.Success(
                packages,
                _localizer[LocalizationKeys.Packages.CatalogRetrieved].Value);
        }
    }
}

