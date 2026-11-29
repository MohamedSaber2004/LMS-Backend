using LMS.Application.Common.Models;
using LMS.Application.Features.Onboarding.DTOs;
using MediatR;

namespace LMS.Application.Features.Onboarding.Queries.GetInstructorOnboardingStatus
{
    public class GetInstructorOnboardingStatusQuery
        : IRequest<Result<InstructorOnboardingStatusDto>>
    {
    }
}
