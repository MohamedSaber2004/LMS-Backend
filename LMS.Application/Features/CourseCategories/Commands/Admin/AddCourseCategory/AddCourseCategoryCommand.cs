using LMS.Application.Common.Models;
using LMS.Application.Features.CourseCategories.DTOs;
using MediatR;

namespace LMS.Application.Features.CourseCategories.Commands.Admin.AddCourseCategory
{
    public class AddCourseCategoryCommand : IRequest<Result<CourseCategoryDto>>
    {
        public string Name { get; set; } = string.Empty;

        public int Order { get; set; }
    }
}
