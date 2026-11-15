using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.CourseCategories.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.CourseCategories.Commands.Admin.AddCourseCategory
{
    public class AddCourseCategoryCommandHandler
        : IRequestHandler<AddCourseCategoryCommand, Result<CourseCategoryDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public AddCourseCategoryCommandHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<CourseCategoryDto>> Handle(
            AddCourseCategoryCommand request,
            CancellationToken cancellationToken)
        {
            var category = CourseCategory.Create(request.Name.Trim(), request.Order);

            await _context.CourseCategories.AddAsync(category, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<CourseCategoryDto>.Success(
                new CourseCategoryDto
                {
                    Id = category.Id,
                    Name = category.Name,
                    Order = category.Order,
                    IsActive = category.IsActive,
                    CourseCount = 0
                },
                _localizer[LocalizationKeys.CourseCategories.CategoryCreatedSuccess].Value,
                StatusCodes.Status201Created);
        }
    }
}
