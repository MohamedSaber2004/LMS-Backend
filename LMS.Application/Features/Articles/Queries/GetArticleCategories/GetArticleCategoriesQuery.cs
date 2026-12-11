using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Articles.DTOs;
using LMS.Application.Localization;
using Microsoft.Extensions.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Articles.Queries.GetArticleCategories
{
    public class GetArticleCategoriesQuery : IRequest<Result<List<ArticleCategoryDto>>>
    {
        public bool ActiveOnly { get; set; } = true;
    }

    public class GetArticleCategoriesQueryHandler : IRequestHandler<GetArticleCategoriesQuery, Result<List<ArticleCategoryDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetArticleCategoriesQueryHandler(ILmsDbContext context, IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<List<ArticleCategoryDto>>> Handle(
            GetArticleCategoriesQuery request,
            CancellationToken cancellationToken)
        {
            var query = _context.ArticleCategories.AsNoTracking();

            if (request.ActiveOnly)
                query = query.Where(c => c.IsActive);

            var categories = await query
                .OrderBy(c => c.Name)
                .Select(c => new ArticleCategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    IsActive = c.IsActive
                })
                .ToListAsync(cancellationToken);

            return Result<List<ArticleCategoryDto>>.Success(categories, _localizer["Articles.CategoriesRetrievedSuccess"].Value);
        }
    }
}
