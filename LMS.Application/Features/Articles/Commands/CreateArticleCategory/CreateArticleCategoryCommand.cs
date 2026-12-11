using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Articles.DTOs;
using LMS.Application.Localization;
using Microsoft.Extensions.Localization;
using LMS.Domain.Entities;
using MediatR;

namespace LMS.Application.Features.Articles.Commands.CreateArticleCategory
{
    public class CreateArticleCategoryCommand : IRequest<Result<ArticleCategoryDto>>
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class CreateArticleCategoryCommandHandler : IRequestHandler<CreateArticleCategoryCommand, Result<ArticleCategoryDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public CreateArticleCategoryCommandHandler(ILmsDbContext context, IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<ArticleCategoryDto>> Handle(
            CreateArticleCategoryCommand request,
            CancellationToken cancellationToken)
        {
            var category = ArticleCategory.Create(request.Name, request.Description, request.IsActive);
            _context.ArticleCategories.Add(category);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<ArticleCategoryDto>.Success(new ArticleCategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                IsActive = category.IsActive
            }, _localizer["Articles.CategoryCreatedSuccess"].Value);
        }
    }
}
