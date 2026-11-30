using LMS.Application.Common.Models;
using LMS.Application.Features.InstructorProfile.DTOs;
using MediatR;

namespace LMS.Application.Features.InstructorProfile.Queries.GetTeacherLearnerProfile
{
    public class GetTeacherLearnerProfileQuery : IRequest<Result<TeacherLearnerProfileDto>>
    {
        public Guid LearnerId { get; set; }
    }
}
