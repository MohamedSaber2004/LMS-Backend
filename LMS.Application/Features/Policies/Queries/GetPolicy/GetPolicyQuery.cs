using LMS.Application.Common.Models;
using LMS.Application.Features.Policies.DTOs;
using LMS.Domain.Enums;
using MediatR;

namespace LMS.Application.Features.Policies.Queries.GetPolicy
{
    public class GetPolicyQuery : IRequest<Result<PolicyDto?>>
    {
        public PolicyType Type { get; set; }
        public PolicyAudience Audience { get; set; } = PolicyAudience.Learner;
    }
}
