using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Articles.DTOs;
using LMS.Application.Localization;
using Microsoft.Extensions.Localization;
using LMS.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Articles.Commands.CreateArticle
{
    public class CreateArticleCommand : IRequest<Result<ArticleDetailsDto>>
    {
        public string Title { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string? CoverImageUrl { get; set; }
        public string? AuthorName { get; set; }
        public Guid CategoryId { get; set; }
        public bool IsPublished { get; set; }
        public string? MetaTitle { get; set; }
        public string? MetaDescription { get; set; }
        public List<string>? MetaKeywords { get; set; }
    }

    public class CreateArticleCommandHandler : IRequestHandler<CreateArticleCommand, Result<ArticleDetailsDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public CreateArticleCommandHandler(ILmsDbContext context, IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<ArticleDetailsDto>> Handle(
            CreateArticleCommand request,
            CancellationToken cancellationToken)
        {
            var category = await _context.ArticleCategories
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == request.CategoryId, cancellationToken);

            if (category is null)
                return Result<ArticleDetailsDto>.Failure("Article category not found.", 404);

            var article = Article.Create(
                request.Title,
                request.Summary,
                request.Content,
                request.CoverImageUrl,
                request.AuthorName,
                request.CategoryId,
                request.IsPublished,
                request.MetaTitle,
                request.MetaDescription,
                request.MetaKeywords);

            _context.Articles.Add(article);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<ArticleDetailsDto>.Success(new ArticleDetailsDto
            {
                Id = article.Id,
                Title = article.Title,
                Summary = article.Summary,
                Content = article.Content,
                CoverImageUrl = article.CoverImageUrl,
                AuthorName = article.AuthorName,
                CategoryId = article.CategoryId,
                CategoryName = category.Name,
                IsPublished = article.IsPublished,
                PublishedAt = article.PublishedAt,
                MetaTitle = article.MetaTitle,
                MetaDescription = article.MetaDescription,
                MetaKeywords = article.MetaKeywords
            }, _localizer["Articles.CreatedSuccess"].Value);
        }
    }
}
