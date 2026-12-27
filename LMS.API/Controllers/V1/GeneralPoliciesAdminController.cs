using Asp.Versioning;
using LMS.API.Filters;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Policies.Commands.Admin.UpdatePolicy;
using LMS.Application.Features.Policies.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Admin · SubAdmin (per granted permission code)]
    /// Admin management of the general platform/legal policy shown on the landing page.
    /// </summary>
    [ApiVersion("1.0")]
    [Route("api/v1/admin/general-policies")]
    [Tags("Admin: General Policies")]
    [RoleAuthorize(UserType.Admin, UserType.SubAdmin)]
    public class GeneralPoliciesAdminController : BaseController
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public GeneralPoliciesAdminController(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        [HttpPut]
        [RequirePermission(AdminPermission.PoliciesUpdate)]
        [ProducesResponseType(typeof(ApiResponse<PolicyDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Update(
            [FromBody] UpdateGeneralPolicyRequest request,
            CancellationToken cancellationToken)
        {
            var policy = await _context.GeneralPolicies.FirstOrDefaultAsync(cancellationToken);

            var sections = request.Sections
                .Select(s => new PolicySection(s.Title.Trim(), s.Body.Trim()))
                .ToArray();

            if (policy is null)
            {
                policy = GeneralPolicy.Create(request.Title.Trim(), sections);
                await _context.GeneralPolicies.AddAsync(policy, cancellationToken);
            }
            else
            {
                policy.Update(request.Title.Trim(), sections);
            }

            await _context.SaveChangesAsync(cancellationToken);

            var dto = new PolicyDto
            {
                Title = policy.Title,
                LastUpdatedAtUtc = policy.UpdatedAt ?? policy.CreatedAt,
                Sections = policy.Sections
                    .Select(s => new PolicySectionDto { Title = s.Title, Body = s.Body })
                    .ToList()
            };

            return FromResult(Result<PolicyDto>.Success(dto, _localizer[LocalizationKeys.Policies.UpdatedSuccess].Value));
        }
    }

    public class UpdateGeneralPolicyRequest
    {
        public string Title { get; set; } = string.Empty;
        public IReadOnlyList<PolicySectionInput> Sections { get; set; } = Array.Empty<PolicySectionInput>();
    }
}
