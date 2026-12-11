using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Localization;
using Microsoft.Extensions.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Articles.Commands.DeleteArticleCategory
{
    public class DeleteArticleCategoryCommand : IRequest<Result<bool>>
    {
        public Guid Id { get; set; }
    }

    public class DeleteArticleCategoryCommandHandler : IRequestHandler<DeleteArticleCategoryCommand, Result<bool>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public DeleteArticleCategoryCommandHandler(ILmsDbContext context, IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<bool>> Handle(
            DeleteArticleCategoryCommand request,
            CancellationToken cancellationToken)
        {
            var category = await _context.ArticleCategories
                .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

            if (category is null)
                return Result<bool>.Failure("Article category not found.", 404);

            var hasArticles = await _context.Articles
                .AnyAsync(a => a.CategoryId == request.Id, cancellationToken);

            if (hasArticles)
                return Result<bool>.Failure("Cannot delete a category that has articles.", 400);

            _context.ArticleCategories.Remove(category);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true, _localizer["Articles.CategoryDeletedSuccess"].Value);
        }
    }
}
