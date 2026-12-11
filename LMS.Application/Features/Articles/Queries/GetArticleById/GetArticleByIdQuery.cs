using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Articles.DTOs;
using LMS.Application.Localization;
using Microsoft.Extensions.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Articles.Queries.GetArticleById
{
    public class GetArticleByIdQuery : IRequest<Result<ArticleDetailsDto>>
    {
        public Guid Id { get; set; }
        public bool PublishedOnly { get; set; } = true;
    }

    public class GetArticleByIdQueryHandler : IRequestHandler<GetArticleByIdQuery, Result<ArticleDetailsDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetArticleByIdQueryHandler(ILmsDbContext context, IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<ArticleDetailsDto>> Handle(
            GetArticleByIdQuery request,
            CancellationToken cancellationToken)
        {
            var query = _context.Articles
                .AsNoTracking()
                .Include(a => a.Category)
                .Where(a => a.Id == request.Id);

            if (request.PublishedOnly)
                query = query.Where(a => a.IsPublished);

            var article = await query
                .Select(a => new ArticleDetailsDto
                {
                    Id = a.Id,
                    Title = a.Title,
                    Summary = a.Summary,
                    Content = a.Content,
                    CoverImageUrl = a.CoverImageUrl,
                    AuthorName = a.AuthorName,
                    CategoryId = a.CategoryId,
                    CategoryName = a.Category.Name,
                    IsPublished = a.IsPublished,
                    PublishedAt = a.PublishedAt,
                    MetaTitle = a.MetaTitle,
                    MetaDescription = a.MetaDescription,
                    MetaKeywords = a.MetaKeywords
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (article is null)
                return Result<ArticleDetailsDto>.Failure("Article not found.", 404);

            return Result<ArticleDetailsDto>.Success(article, _localizer["Articles.RetrievedSuccess"].Value);
        }
    }
}
