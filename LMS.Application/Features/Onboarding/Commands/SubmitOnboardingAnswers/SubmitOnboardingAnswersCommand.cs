using LMS.Application.Common.Models;
using LMS.Application.Features.Onboarding.DTOs;
using LMS.Domain.Enums;
using MediatR;

namespace LMS.Application.Features.Onboarding.Commands.SubmitOnboardingAnswers
{
    public class OnboardingAnswerInput
    {
        public Guid QuestionId { get; set; }
        public List<Guid>? OptionIds { get; set; }
        public decimal? NumericValue { get; set; }
    }

    public class SubmitOnboardingAnswersCommand : IRequest<Result<string>>
    {
        public List<OnboardingAnswerInput>? Answers { get; set; }

        /// <summary>Set by the controller from the route/role; never trusted from the client.</summary>
        public OnboardingAudience Audience { get; set; } = OnboardingAudience.Learner;
    }
}
