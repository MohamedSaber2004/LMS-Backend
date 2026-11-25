using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.SupportCategories.DTOs;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.SupportCategories.Commands.UpdateSupportCategory
{
    public class UpdateSupportCategoryCommandHandler
        : IRequestHandler<UpdateSupportCategoryCommand, Result<SupportCategoryDto>>
    {
        private readonly ILmsDbContext _context;

        public UpdateSupportCategoryCommandHandler(ILmsDbContext context)
        {
            _context = context;
        }

        public async Task<Result<SupportCategoryDto>> Handle(
            UpdateSupportCategoryCommand request,
            CancellationToken cancellationToken)
        {
            var category = await _context.SupportCategories
                .Include(c => c.Tickets)
                .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

            if (category == null)
            {
                return Result<SupportCategoryDto>.Failure("Category", "Support category not found", StatusCodes.Status404NotFound);
            }

            var duplicateName = await _context.SupportCategories
                .AnyAsync(c => c.Id != request.Id && c.Name.ToLower() == request.Name.Trim().ToLower(), cancellationToken);

            if (duplicateName)
            {
                return Result<SupportCategoryDto>.Failure("Name", "Another category with this name already exists", StatusCodes.Status409Conflict);
            }

            category.Update(request.Name.Trim(), request.Order, request.Description?.Trim(), request.IsActive);
            await _context.SaveChangesAsync(cancellationToken);

            var dto = new SupportCategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                Order = category.Order,
                IsActive = category.IsActive,
                TicketsCount = category.Tickets.Count
            };

            return Result<SupportCategoryDto>.Success(dto, "Support category updated successfully");
        }
    }
}
