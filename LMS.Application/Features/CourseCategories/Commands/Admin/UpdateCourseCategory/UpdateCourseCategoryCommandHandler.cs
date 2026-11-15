using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.CourseCategories.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.CourseCategories.Commands.Admin.UpdateCourseCategory
{
    public class UpdateCourseCategoryCommandHandler
        : IRequestHandler<UpdateCourseCategoryCommand, Result<CourseCategoryDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public UpdateCourseCategoryCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<CourseCategoryDto>> Handle(
            UpdateCourseCategoryCommand request,
            CancellationToken cancellationToken)
        {
            var category = await _context.CourseCategories
                .FirstOrDefaultAsync(item => item.Id == request.Id, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.CourseCategories.CategoryNotFound);

            category.Update(request.Name.Trim(), request.Order);
            category.SetActiveState(request.IsActive, _currentUserService.UserId.ToString());

            await _context.SaveChangesAsync(cancellationToken);

            var courseCount = await _context.Courses
                .CountAsync(course => course.CategoryId == category.Id, cancellationToken);

            return Result<CourseCategoryDto>.Success(
                new CourseCategoryDto
                {
                    Id = category.Id,
                    Name = category.Name,
                    Order = category.Order,
                    IsActive = category.IsActive,
                    CourseCount = courseCount
                },
                _localizer[LocalizationKeys.CourseCategories.CategoryUpdatedSuccess].Value);
        }
    }
}
