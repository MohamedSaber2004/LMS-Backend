using LMS.Application.Common.Models;
using LMS.Application.Features.CourseCategories.DTOs;
using MediatR;

namespace LMS.Application.Features.CourseCategories.Queries.GetCourseCategories
{
    public class GetCourseCategoriesQuery : IRequest<Result<IReadOnlyCollection<CourseCategoryDto>>>
    {
    }
}
