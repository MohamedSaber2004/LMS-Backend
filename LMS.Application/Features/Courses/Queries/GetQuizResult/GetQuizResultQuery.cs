using LMS.Application.Common.Models;
using LMS.Application.Features.Courses.DTOs;
using MediatR;

namespace LMS.Application.Features.Courses.Queries.GetQuizResult
{
    public class GetQuizResultQuery : IRequest<Result<MobileQuizResultDto>>
    {
        public Guid LessonId { get; set; }
    }
}
