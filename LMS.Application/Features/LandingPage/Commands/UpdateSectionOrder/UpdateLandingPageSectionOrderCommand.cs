using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.LandingPage.DTOs;
using LMS.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.LandingPage.Commands.UpdateSectionOrder
{
    public class UpdateLandingPageSectionOrderCommand : IRequest<Result<List<SectionOrderDto>>>
    {
        public List<SectionOrderDto> Sections { get; set; } = new();
    }

    public class UpdateLandingPageSectionOrderCommandHandler : IRequestHandler<UpdateLandingPageSectionOrderCommand, Result<List<SectionOrderDto>>>
    {
        private readonly ILmsDbContext _context;

        public UpdateLandingPageSectionOrderCommandHandler(ILmsDbContext context)
        {
            _context = context;
        }

        public async Task<Result<List<SectionOrderDto>>> Handle(UpdateLandingPageSectionOrderCommand request, CancellationToken cancellationToken)
        {
            var existing = await _context.LandingPageSectionOrders.ToListAsync(cancellationToken);

            foreach (var item in request.Sections)
            {
                var entity = existing.FirstOrDefault(x => x.SectionKey.Equals(item.SectionKey, StringComparison.OrdinalIgnoreCase));
                if (entity == null)
                {
                    _context.LandingPageSectionOrders.Add(new LandingPageSectionOrder
                    {
                        SectionKey = item.SectionKey,
                        DisplayOrder = item.DisplayOrder,
                        IsVisible = item.IsVisible
                    });
                }
                else
                {
                    entity.DisplayOrder = item.DisplayOrder;
                    entity.IsVisible = item.IsVisible;
                }
            }

            await _context.SaveChangesAsync(cancellationToken);

            var updated = await _context.LandingPageSectionOrders
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.DisplayOrder)
                .Select(x => new SectionOrderDto
                {
                    SectionKey = x.SectionKey,
                    DisplayOrder = x.DisplayOrder,
                    IsVisible = x.IsVisible
                })
                .ToListAsync(cancellationToken);

            return Result<List<SectionOrderDto>>.Success(updated);
        }
    }
}
