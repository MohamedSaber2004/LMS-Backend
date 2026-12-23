using LMS.Application.Common.Models;
using LMS.Application.Features.Sessions.DTOs;
using MediatR;

namespace LMS.Application.Features.Sessions.Queries.GetTeacherScheduleSegments
{
    public class GetTeacherScheduleSegmentsQuery : IRequest<Result<TeacherScheduleDto>>
    {
        public GetTeacherScheduleSegmentsQuery() { }

        public Guid InstructorId { get; set; }

        public DateOnly From { get; set; }

        public DateOnly To { get; set; }

        public int? DurationMinutes { get; set; }
    }
}
