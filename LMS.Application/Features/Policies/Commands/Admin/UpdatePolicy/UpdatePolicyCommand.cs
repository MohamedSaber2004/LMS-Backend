using LMS.Application.Common.Models;
using LMS.Application.Features.Policies.DTOs;
using LMS.Domain.Enums;
using MediatR;

namespace LMS.Application.Features.Policies.Commands.Admin.UpdatePolicy
{
    public class PolicySectionInput
    {
        public string Title { get; set; } = string.Empty;

        public string Body { get; set; } = string.Empty;
    }

    public class UpdatePolicyCommand : IRequest<Result<PolicyDto>>
    {
        public PolicyType Type { get; set; }

        public PolicyAudience Audience { get; set; } = PolicyAudience.Learner;

        public string Title { get; set; } = string.Empty;

        public IReadOnlyList<PolicySectionInput> Sections { get; set; } = Array.Empty<PolicySectionInput>();
    }
}
