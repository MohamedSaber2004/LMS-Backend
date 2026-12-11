using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Articles.DTOs;
using LMS.Application.Localization;
using Microsoft.Extensions.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Articles.Queries.GetArticles
{
    public class GetArticlesQuery : IRequest<Result<List<ArticleListItemDto>>>
    {
        public Guid? CategoryId { get; set; }
        public string? Search { get; set; }
        public bool? IsPublished { get; set; }
        public bool PublishedOnly { get; set; } = true;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class GetArticlesQueryHandler : IRequestHandler<GetArticlesQuery, Result<List<ArticleListItemDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetArticlesQueryHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<List<ArticleListItemDto>>> Handle(
            GetArticlesQuery request,
            CancellationToken cancellationToken)
        {
            var query = _context.Articles
                .AsNoTracking()
                .Include(a => a.Category)
                .AsQueryable();

            if (request.PublishedOnly)
                query = query.Where(a => a.IsPublished);
            else if (request.IsPublished.HasValue)
                query = query.Where(a => a.IsPublished == request.IsPublished.Value);

            if (request.CategoryId.HasValue)
                query = query.Where(a => a.CategoryId == request.CategoryId.Value);

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var term = request.Search.Trim().ToLower();
                query = query.Where(a =>
                    a.Title.ToLower().Contains(term) ||
                    a.Summary.ToLower().Contains(term));
            }

            var page = Math.Max(1, request.PageNumber);
            var size = Math.Clamp(request.PageSize, 1, 100);

            var items = await query
                .OrderByDescending(a => a.PublishedAt ?? a.CreatedAt)
                .Skip((page - 1) * size)
                .Take(size)
                .Select(a => new ArticleListItemDto
                {
                    Id = a.Id,
                    Title = a.Title,
                    Summary = a.Summary,
                    CoverImageUrl = a.CoverImageUrl,
                    AuthorName = a.AuthorName,
                    CategoryId = a.CategoryId,
                    CategoryName = a.Category.Name,
                    IsPublished = a.IsPublished,
                    PublishedAt = a.PublishedAt
                })
                .ToListAsync(cancellationToken);

            return Result<List<ArticleListItemDto>>.Success(items, _localizer["Articles.RetrievedSuccess"].Value);
        }
    }
}
