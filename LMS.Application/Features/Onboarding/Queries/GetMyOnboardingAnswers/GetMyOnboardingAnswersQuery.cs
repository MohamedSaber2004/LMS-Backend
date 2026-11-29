using LMS.Application.Common.Models;
using LMS.Application.Features.Onboarding.DTOs;
using LMS.Domain.Enums;
using MediatR;

namespace LMS.Application.Features.Onboarding.Queries.GetMyOnboardingAnswers
{
    public class GetMyOnboardingAnswersQuery : IRequest<Result<IReadOnlyCollection<OnboardingAnswerGroupDto>>>
    {
        public GetMyOnboardingAnswersQuery() { }

        public OnboardingAudience Audience { get; set; } = OnboardingAudience.Learner;
    }
}
