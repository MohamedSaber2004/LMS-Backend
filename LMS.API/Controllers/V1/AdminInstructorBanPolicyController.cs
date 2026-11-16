using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.InstructorBanPolicy.Commands.UpdateInstructorBanPolicy;
using LMS.Application.Features.InstructorBanPolicy.DTOs;
using LMS.Application.Features.InstructorBanPolicy.Queries.GetInstructorBanPolicy;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Admin · SubAdmin (per granted permission code)]
    /// Admin control of the automatic instructor ban: every no-show or teacher-initiated
    /// cancellation bans instantly for the configured duration, then the system lifts it.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Admin.Settings.InstructorBan)]
    [Tags("Admin: Instructor ban policy")]
    [RoleAuthorize]
    public class AdminInstructorBanPolicyController : BaseController
    {
        /// <summary>
        /// Current ban policy. Before the admin saves anything the defaults apply:
        /// automatic ban enabled for 48 hours.
        /// </summary>
        [HttpGet]
        [RequirePermission(AdminPermission.TeachersRead)]
        [ProducesResponseType(typeof(ApiResponse<InstructorBanPolicyDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Get(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetInstructorBanPolicyQuery(), cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Save the ban policy. <c>durationHours</c> must be between 1 and 8760 and applies to every
        /// ban cause; new bans use it immediately. Disabling <c>autoBanEnabled</c> stops automatic
        /// bans while keeping the automatic lift for bans already issued.
        /// </summary>
        [HttpPut]
        [RequirePermission(AdminPermission.TeachersUpdate)]
        [ProducesResponseType(typeof(ApiResponse<InstructorBanPolicyDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Update(
            [FromBody] UpdateInstructorBanPolicyCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }
    }
}
