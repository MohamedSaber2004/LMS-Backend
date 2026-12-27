using Asp.Versioning;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Policies.DTOs;
using LMS.Application.Localization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Public]
    /// Read-only access to the general platform/legal policy shown on the landing page.
    /// </summary>
    [ApiVersion("1.0")]
    [Route("api/v1/general-policies")]
    [Tags("General Policies (Public)")]
    public class GeneralPoliciesController : BaseController
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public GeneralPoliciesController(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<PolicyDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Get(CancellationToken cancellationToken)
        {
            var policy = await _context.GeneralPolicies
                .AsNoTracking()
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Policies.NotFound, "General Policy");

            var dto = new PolicyDto
            {
                Title = policy.Title,
                LastUpdatedAtUtc = policy.UpdatedAt ?? policy.CreatedAt,
                Sections = policy.Sections
                    .Select(s => new PolicySectionDto { Title = s.Title, Body = s.Body })
                    .ToList()
            };

            return FromResult(Result<PolicyDto>.Success(dto, _localizer[LocalizationKeys.Policies.Retrieved].Value));
        }
    }
}
