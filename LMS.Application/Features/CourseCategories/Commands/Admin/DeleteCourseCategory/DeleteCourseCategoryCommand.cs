using LMS.Application.Common.Models;
using MediatR;

namespace LMS.Application.Features.CourseCategories.Commands.Admin.DeleteCourseCategory
{
    public class DeleteCourseCategoryCommand : IRequest<Result<string>>
    {
        public Guid Id { get; set; }
    }
}
