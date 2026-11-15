using LMS.Application.Common.Models;
using LMS.Application.Features.CourseCategories.DTOs;
using MediatR;

namespace LMS.Application.Features.CourseCategories.Queries.GetActiveCourseCategories
{
    public class GetActiveCourseCategoriesQuery
        : IRequest<Result<IReadOnlyCollection<CourseCategoryDto>>>
    {
    }
}
