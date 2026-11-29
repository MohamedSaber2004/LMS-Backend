using LMS.Application.Common.Models;
using LMS.Application.Features.Onboarding.DTOs;
using LMS.Domain.Enums;
using MediatR;

namespace LMS.Application.Features.Onboarding.Queries.GetActiveOnboardingQuestions
{
    public class GetActiveOnboardingQuestionsQuery
        : IRequest<Result<IReadOnlyCollection<OnboardingQuestionDto>>>
    {
        public OnboardingAudience Audience { get; set; } = OnboardingAudience.Learner;
    }
}
