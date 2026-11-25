using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.LearnerDevices.Commands.DeleteLearnerDevice;
using LMS.Application.Features.LearnerDevices.Commands.ResetLearnerDevices;
using LMS.Application.Features.LearnerDevices.DTOs;
using LMS.Application.Features.LearnerDevices.Queries.GetLearnerDeviceById;
using LMS.Application.Features.LearnerDevices.Queries.GetLearnerDevices;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Admin · SubAdmin (per granted permission code)]
    /// Admin view of a learner's registered devices and the escape hatch when a learner needs to
    /// replace one: removing a device frees its slot for the next sign-in immediately.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Admin.LearnerDevices.Base)]
    [Tags("Admin: Learner devices")]
    [RoleAuthorize]
    public class AdminLearnerDevicesController : BaseController
    {
        /// <summary>
        /// Every device registered for the learner, most recently seen first. <c>isActiveNow</c>
        /// marks the devices that currently count toward the 2-device limit.
        /// </summary>
        [HttpGet(ApiRoutes.Admin.LearnerDevices.GetAll)]
        [RequirePermission(AdminPermission.LearnerDevicesRead)]
        [ProducesResponseType(typeof(ApiResponse<LearnerDevicesOverviewDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByLearner(
            [FromRoute] Guid learnerId,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new GetLearnerDevicesQuery { LearnerId = learnerId },
                cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Get a specific registered device for the learner.
        /// </summary>
        [HttpGet(ApiRoutes.Admin.LearnerDevices.GetById)]
        [RequirePermission(AdminPermission.LearnerDevicesRead)]
        [ProducesResponseType(typeof(ApiResponse<LearnerDeviceDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(
            [FromRoute] Guid learnerId,
            [FromRoute] Guid deviceId,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new GetLearnerDeviceByIdQuery { LearnerId = learnerId, DeviceId = deviceId },
                cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Permanently remove one device; its slot is free for a new device at the next sign-in.
        /// </summary>
        [HttpDelete(ApiRoutes.Admin.LearnerDevices.DeleteById)]
        [RequirePermission(AdminPermission.LearnerDevicesDelete)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(
            [FromRoute] Guid learnerId,
            [FromRoute] Guid deviceId,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new DeleteLearnerDeviceCommand { LearnerId = learnerId, DeviceId = deviceId },
                cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Remove every registered device for the learner; the account can register up to 2 devices
        /// again at the next sign-ins.
        /// </summary>
        [HttpDelete(ApiRoutes.Admin.LearnerDevices.ResetAll)]
        [RequirePermission(AdminPermission.LearnerDevicesDelete)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ResetAll(
            [FromRoute] Guid learnerId,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new ResetLearnerDevicesCommand { LearnerId = learnerId },
                cancellationToken);
            return FromResult(result);
        }
    }
}
