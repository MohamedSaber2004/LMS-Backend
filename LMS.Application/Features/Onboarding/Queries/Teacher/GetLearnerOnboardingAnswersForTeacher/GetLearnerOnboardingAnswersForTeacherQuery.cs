using LMS.Application.Common.Models;
using LMS.Application.Features.Onboarding.DTOs;
using MediatR;

namespace LMS.Application.Features.Onboarding.Queries.Teacher.GetLearnerOnboardingAnswersForTeacher
{
    public class GetLearnerOnboardingAnswersForTeacherQuery
        : IRequest<Result<LearnerOnboardingAnswersDto>>
    {
        public Guid LearnerId { get; set; }
    }
}
