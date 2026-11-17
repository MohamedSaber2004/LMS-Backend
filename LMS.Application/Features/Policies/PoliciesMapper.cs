using LMS.Application.Features.Policies.DTOs;
using LMS.Domain.Entities;

namespace LMS.Application.Features.Policies
{
    public static class PoliciesMapper
    {
        public static PolicyDto ToDto(Policy policy) => new()
        {
            Type = policy.Type,
            Title = policy.Title,
            LastUpdatedAtUtc = policy.UpdatedAt ?? policy.CreatedAt,
            Sections = policy.Sections
                .Select(section => new PolicySectionDto
                {
                    Title = section.Title,
                    Body = section.Body
                })
                .ToArray()
        };
    }
}
