using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Banners.DTOs;
using LMS.Application.Features.Banners.Mappings;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Banners.Queries.GetAllBannersAdmin
{
    public class GetAllBannersAdminQueryHandler : IRequestHandler<GetAllBannersAdminQuery, Result<IReadOnlyCollection<BannerDto>>>
    {
        private readonly ILmsDbContext _context;

        public GetAllBannersAdminQueryHandler(ILmsDbContext context)
        {
            _context = context;
        }

        public async Task<Result<IReadOnlyCollection<BannerDto>>> Handle(GetAllBannersAdminQuery request, CancellationToken cancellationToken)
        {
            var query = _context.Banners.AsNoTracking();

            if (request.IsActive.HasValue)
            {
                query = query.Where(b => b.IsActive == request.IsActive.Value);
            }

            var entities = await query
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync(cancellationToken);

            var dtos = entities.Select(b => b.ToDto()).ToList();

            return Result<IReadOnlyCollection<BannerDto>>.Success(dtos);
        }
    }
}
