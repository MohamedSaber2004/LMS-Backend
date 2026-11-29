using LMS.Application.Common.Models;
using LMS.Application.Features.Onboarding.DTOs;
using MediatR;

namespace LMS.Application.Features.Onboarding.Queries.Admin.GetInstructorOnboardingAnswersPagginated
{
    public enum InstructorOnboardingStatusFilter
    {
        All = 0,
        Completed = 1,
        Pending = 2
    }

    public class GetInstructorOnboardingAnswersPagginatedQuery
        : IRequest<Result<PagginatedResult<InstructorOnboardingSummaryDto>>>
    {
        public Guid? InstructorId { get; set; }
        public Guid? UserId { get; set; }
        public Guid? QuestionId { get; set; }
        public Guid? OptionId { get; set; }
        public string? Search { get; set; }
        public InstructorOnboardingStatusFilter Status { get; set; } = InstructorOnboardingStatusFilter.All;
        public int PageNumber { get; set; } = PagginatedResult<InstructorOnboardingSummaryDto>.DefaultPageNumber;
        public int PageSize { get; set; } = PagginatedResult<InstructorOnboardingSummaryDto>.DefaultPageSize;
    }
}
