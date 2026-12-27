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
            var assignedInstructors = await _context.PackageTierInstructors
                .AsNoTracking()
                .Where(pti => tierIds.Contains(pti.PackageTierId))
                .Select(pti => new
                {
                    pti.PackageTierId,
                    Instructor = new PackageTierInstructorDto
                    {
                        InstructorId = pti.InstructorId,
                        FullName = pti.Instructor.User != null ? pti.Instructor.User.FullName : string.Empty,
                        Email = pti.Instructor.User != null ? pti.Instructor.User.Email : null,
                        ProfileImageUrl = pti.Instructor.User != null ? pti.Instructor.User.ProfilePictureUrl : null
                    }
                })
                .ToListAsync(cancellationToken);

            var instructorsByTier = assignedInstructors
                .GroupBy(x => x.PackageTierId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.Instructor).ToList());

            var items = tiers.Select(t =>
            {
                var dto = PackageTierMapper.ToDto(t);
                if (instructorsByTier.TryGetValue(t.Id, out var list))
                {
                    dto.Instructors = list;
                    dto.InstructorIds = list.Select(i => i.InstructorId).ToList();
                    dto.AssignedInstructorsCount = list.Count;
                }
                return dto;
            }).ToList();

            return Result<IReadOnlyCollection<PackageTierDto>>.Success(
                items,
                _localizer[LocalizationKeys.Packages.TiersRetrieved].Value);
        }
    }
}
