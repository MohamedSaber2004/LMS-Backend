using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.CourseCategories.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.CourseCategories.Queries.GetCourseCategories
{
    public class GetCourseCategoriesQueryHandler
        : IRequestHandler<GetCourseCategoriesQuery, Result<IReadOnlyCollection<CourseCategoryDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetCourseCategoriesQueryHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<IReadOnlyCollection<CourseCategoryDto>>> Handle(
            GetCourseCategoriesQuery request,
            CancellationToken cancellationToken)
        {
            var categories = await _context.CourseCategories
                .AsNoTracking()
                .OrderBy(category => category.Order)
                .ThenBy(category => category.Name)
                .Select(category => new CourseCategoryDto
                {
                    Id = category.Id,
                    Name = category.Name,
                    Order = category.Order,
                    IsActive = category.IsActive,
                    CourseCount = category.Courses.Count
                })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyCollection<CourseCategoryDto>>.Success(
                categories,
                _localizer[LocalizationKeys.CourseCategories.CategoriesRetrieved].Value);
        }
    }
}
