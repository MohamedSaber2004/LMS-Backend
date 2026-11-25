using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.SupportCategories.DTOs;
using LMS.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.SupportCategories.Commands.AddSupportCategory
{
    public class AddSupportCategoryCommandHandler
        : IRequestHandler<AddSupportCategoryCommand, Result<SupportCategoryDto>>
    {
        private readonly ILmsDbContext _context;

        public AddSupportCategoryCommandHandler(ILmsDbContext context)
        {
            _context = context;
        }

        public async Task<Result<SupportCategoryDto>> Handle(
            AddSupportCategoryCommand request,
            CancellationToken cancellationToken)
        {
            var exists = await _context.SupportCategories
                .AnyAsync(c => c.Name.ToLower() == request.Name.Trim().ToLower(), cancellationToken);

            if (exists)
            {
                return Result<SupportCategoryDto>.Failure("Name", "A category with this name already exists", StatusCodes.Status409Conflict);
            }

            var category = SupportCategory.Create(
                request.Name.Trim(),
                request.Order,
                request.Description?.Trim());

            await _context.SupportCategories.AddAsync(category, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            var dto = new SupportCategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                Order = category.Order,
                IsActive = category.IsActive,
                TicketsCount = 0
            };

            return Result<SupportCategoryDto>.Success(dto, "Support category created successfully", StatusCodes.Status201Created);
        }
    }
}
