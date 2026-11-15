using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.CourseCategories.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.CourseCategories.Queries.GetActiveCourseCategories
{
    public class GetActiveCourseCategoriesQueryHandler
        : IRequestHandler<GetActiveCourseCategoriesQuery, Result<IReadOnlyCollection<CourseCategoryDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetActiveCourseCategoriesQueryHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<IReadOnlyCollection<CourseCategoryDto>>> Handle(
            GetActiveCourseCategoriesQuery request,
            CancellationToken cancellationToken)
        {
            var categories = await _context.CourseCategories
                .AsNoTracking()
                .Where(category => category.IsActive)
                .OrderBy(category => category.Order)
                .ThenBy(category => category.Name)
                .Select(category => new CourseCategoryDto
                {
                    Id = category.Id,
                    Name = category.Name,
                    Order = category.Order,
                    IsActive = category.IsActive,
                    CourseCount = category.Courses.Count(course => course.IsActive
                        && course.Lessons.Any(lesson => lesson.IsActive))
                })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyCollection<CourseCategoryDto>>.Success(
                categories,
                _localizer[LocalizationKeys.CourseCategories.CategoriesRetrieved].Value);
        }
    }
}
