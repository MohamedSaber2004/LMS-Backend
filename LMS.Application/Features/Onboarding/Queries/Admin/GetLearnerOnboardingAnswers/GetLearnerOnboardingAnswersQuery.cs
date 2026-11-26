using LMS.Application.Common.Models;
using LMS.Application.Features.Onboarding.DTOs;
using MediatR;

namespace LMS.Application.Features.Onboarding.Queries.Admin.GetLearnerOnboardingAnswers
{
    public class GetLearnerOnboardingAnswersQuery : IRequest<Result<LearnerOnboardingAnswersDto>>
    {
        public Guid? LearnerId { get; set; }
        public Guid? UserId { get; set; }
    }
}
