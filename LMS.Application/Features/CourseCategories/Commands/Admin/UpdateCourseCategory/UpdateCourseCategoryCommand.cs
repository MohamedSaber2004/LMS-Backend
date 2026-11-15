using LMS.Application.Common.Models;
using LMS.Application.Features.CourseCategories.DTOs;
using MediatR;

namespace LMS.Application.Features.CourseCategories.Commands.Admin.UpdateCourseCategory
{
    public class UpdateCourseCategoryCommand : IRequest<Result<CourseCategoryDto>>
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int Order { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
