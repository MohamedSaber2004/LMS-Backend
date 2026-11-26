using LMS.Application.Common.Models;
using LMS.Application.Features.Onboarding.DTOs;
using MediatR;

namespace LMS.Application.Features.Onboarding.Queries.Admin.GetLearnerOnboardingAnswersPagginated
{
    public class GetLearnerOnboardingAnswersPagginatedQuery
        : IRequest<Result<PagginatedResult<LearnerOnboardingSummaryDto>>>
    {
        public Guid? LearnerId { get; set; }
        public Guid? UserId { get; set; }
        public Guid? QuestionId { get; set; }
        public Guid? OptionId { get; set; }
        public string? Search { get; set; }
        public int PageNumber { get; set; } = PagginatedResult<LearnerOnboardingSummaryDto>.DefaultPageNumber;
        public int PageSize { get; set; } = PagginatedResult<LearnerOnboardingSummaryDto>.DefaultPageSize;
    }
}
