using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Banners.DTOs;
using LMS.Application.Features.Banners.Mappings;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Banners.Queries.GetActiveBanners
{
    public class GetActiveBannersQueryHandler : IRequestHandler<GetActiveBannersQuery, Result<IReadOnlyCollection<BannerDto>>>
    {
        private readonly ILmsDbContext _context;

        public GetActiveBannersQueryHandler(ILmsDbContext context)
        {
            _context = context;
        }

        public async Task<Result<IReadOnlyCollection<BannerDto>>> Handle(GetActiveBannersQuery request, CancellationToken cancellationToken)
        {
            var entities = await _context.Banners
                .AsNoTracking()
                .Where(b => b.IsActive)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync(cancellationToken);

            var dtos = entities.Select(b => b.ToDto()).ToList();

            return Result<IReadOnlyCollection<BannerDto>>.Success(dtos);
        }
    }
}
