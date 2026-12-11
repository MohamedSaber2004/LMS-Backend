using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Articles.DTOs;
using LMS.Application.Localization;
using Microsoft.Extensions.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Articles.Commands.UpdateArticleCategory
{
    public class UpdateArticleCategoryCommand : IRequest<Result<ArticleCategoryDto>>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class UpdateArticleCategoryCommandHandler : IRequestHandler<UpdateArticleCategoryCommand, Result<ArticleCategoryDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public UpdateArticleCategoryCommandHandler(ILmsDbContext context, IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<ArticleCategoryDto>> Handle(
            UpdateArticleCategoryCommand request,
            CancellationToken cancellationToken)
        {
            var category = await _context.ArticleCategories
                .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

            if (category is null)
                return Result<ArticleCategoryDto>.Failure("Article category not found.", 404);

            category.Update(request.Name, request.Description, request.IsActive);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<ArticleCategoryDto>.Success(new ArticleCategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                IsActive = category.IsActive
            }, _localizer["Articles.CategoryUpdatedSuccess"].Value);
        }
    }
}
