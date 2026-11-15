using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.CourseCategories.Commands.Admin.DeleteCourseCategory
{
    public class DeleteCourseCategoryCommandHandler
        : IRequestHandler<DeleteCourseCategoryCommand, Result<string>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public DeleteCourseCategoryCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<string>> Handle(
            DeleteCourseCategoryCommand request,
            CancellationToken cancellationToken)
        {
            var category = await _context.CourseCategories
                .FirstOrDefaultAsync(item => item.Id == request.Id, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.CourseCategories.CategoryNotFound);

            category.MarkAsDeleted(_currentUserService.UserId.ToString());

            await _context.SaveChangesAsync(cancellationToken);

            var message = _localizer[LocalizationKeys.CourseCategories.CategoryDeletedSuccess].Value;
            return Result<string>.Success(message, message);
        }
    }
}
