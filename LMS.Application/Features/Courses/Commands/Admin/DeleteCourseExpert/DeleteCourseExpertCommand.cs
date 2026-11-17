using LMS.Application.Common.Models;
using MediatR;

namespace LMS.Application.Features.Courses.Commands.Admin.DeleteCourseExpert
{
    public class DeleteCourseExpertCommand : IRequest<Result<string>>
    {
        public Guid ExpertId { get; set; }
    }
}
