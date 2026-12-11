using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Localization;
using Microsoft.Extensions.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Articles.Commands.DeleteArticle
{
    public class DeleteArticleCommand : IRequest<Result<bool>>
    {
        public Guid Id { get; set; }
    }

    public class DeleteArticleCommandHandler : IRequestHandler<DeleteArticleCommand, Result<bool>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public DeleteArticleCommandHandler(ILmsDbContext context, IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<bool>> Handle(
            DeleteArticleCommand request,
            CancellationToken cancellationToken)
        {
            var article = await _context.Articles
                .FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);

            if (article is null)
                return Result<bool>.Failure("Article not found.", 404);

            _context.Articles.Remove(article);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true, _localizer["Articles.DeletedSuccess"].Value);
        }
    }
}
