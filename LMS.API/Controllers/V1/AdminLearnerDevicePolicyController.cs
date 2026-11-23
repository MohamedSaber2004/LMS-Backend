using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.LearnerDevices.Commands.UpdateLearnerDevicePolicy;
using LMS.Application.Features.LearnerDevices.DTOs;
using LMS.Application.Features.LearnerDevices.Queries.GetLearnerDevicePolicy;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Admin · SubAdmin (per granted permission code)]
    /// Admin control of the learner device policy. Every learner with an active subscription is
    /// limited to 2 registered devices; a device stops counting after the configured inactivity
    /// window without a sign-in.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Admin.Settings.LearnerDevicePolicy)]
    [Tags("Admin: Learner device policy")]
    [RoleAuthorize]
    public class AdminLearnerDevicePolicyController : BaseController
    {
        /// <summary>
        /// Current device policy. Before the admin saves anything the defaults apply:
        /// a device stops counting after 30 days without a sign-in.
        /// </summary>
        [HttpGet]
        [RequirePermission(AdminPermission.LearnerDevicesRead)]
        [ProducesResponseType(typeof(ApiResponse<LearnerDevicePolicyDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Get(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetLearnerDevicePolicyQuery(), cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Save the device policy. <c>inactivityDays</c> must be between 1 and 365 and applies to
        /// every sign-in from now on; devices already registered count again only if they sign in
        /// inside the new window.
        /// </summary>
        [HttpPut]
        [RequirePermission(AdminPermission.LearnerDevicesUpdate)]
        [ProducesResponseType(typeof(ApiResponse<LearnerDevicePolicyDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Update(
            [FromBody] UpdateLearnerDevicePolicyCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }
    }
}
