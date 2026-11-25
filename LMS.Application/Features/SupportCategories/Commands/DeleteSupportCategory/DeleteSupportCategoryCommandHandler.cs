using LMS.API.Services;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.SupportCategories.Commands.DeleteSupportCategory
{
    public class DeleteSupportCategoryCommandHandler
        : IRequestHandler<DeleteSupportCategoryCommand, Result<bool>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public DeleteSupportCategoryCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<Result<bool>> Handle(
            DeleteSupportCategoryCommand request,
            CancellationToken cancellationToken)
        {
            var category = await _context.SupportCategories
                .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

            if (category == null)
            {
                return Result<bool>.Failure("Category", "Support category not found", StatusCodes.Status404NotFound);
            }

            category.MarkAsDeleted(_currentUserService.UserId.ToString());
            await _context.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true, "Support category deleted successfully");
        }
    }
}
