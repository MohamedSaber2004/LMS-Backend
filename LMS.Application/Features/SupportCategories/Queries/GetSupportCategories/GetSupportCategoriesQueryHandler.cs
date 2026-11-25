using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.SupportCategories.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.SupportCategories.Queries.GetSupportCategories
{
    public class GetSupportCategoriesQueryHandler
        : IRequestHandler<GetSupportCategoriesQuery, Result<IReadOnlyCollection<SupportCategoryDto>>>
    {
        private readonly ILmsDbContext _context;

        public GetSupportCategoriesQueryHandler(ILmsDbContext context)
        {
            _context = context;
        }

        public async Task<Result<IReadOnlyCollection<SupportCategoryDto>>> Handle(
            GetSupportCategoriesQuery request,
            CancellationToken cancellationToken)
        {
            var categories = await _context.SupportCategories
                .AsNoTracking()
                .Include(c => c.Tickets)
                .OrderBy(c => c.Order)
                .ThenBy(c => c.CreatedAt)
                .Select(c => new SupportCategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    Order = c.Order,
                    IsActive = c.IsActive,
                    TicketsCount = c.Tickets.Count
                })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyCollection<SupportCategoryDto>>.Success(categories);
        }
    }
}
