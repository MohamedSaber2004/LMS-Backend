using LMS.Application.Common.Models;
using LMS.Application.Features.InstructorBanPolicy.DTOs;
using MediatR;

namespace LMS.Application.Features.InstructorBanPolicy.Queries.GetInstructorBanPolicy
{
    public class GetInstructorBanPolicyQuery
        : IRequest<Result<InstructorBanPolicyDto>>
    {
    }
}
