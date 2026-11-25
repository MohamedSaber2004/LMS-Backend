using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.SupportCategories.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.SupportCategories.Queries.GetActiveSupportCategories
{
    public class GetActiveSupportCategoriesQueryHandler
        : IRequestHandler<GetActiveSupportCategoriesQuery, Result<IReadOnlyCollection<SupportCategoryDto>>>
    {
        private readonly ILmsDbContext _context;

        public GetActiveSupportCategoriesQueryHandler(ILmsDbContext context)
        {
            _context = context;
        }

        public async Task<Result<IReadOnlyCollection<SupportCategoryDto>>> Handle(
            GetActiveSupportCategoriesQuery request,
            CancellationToken cancellationToken)
        {
            var categories = await _context.SupportCategories
                .AsNoTracking()
                .Where(c => c.IsActive)
                .OrderBy(c => c.Order)
                .ThenBy(c => c.CreatedAt)
                .Select(c => new SupportCategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    Order = c.Order,
                    IsActive = c.IsActive,
                    TicketsCount = 0
                })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyCollection<SupportCategoryDto>>.Success(categories);
        }
    }
}
