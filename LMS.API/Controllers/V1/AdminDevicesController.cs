using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.LearnerDevices.DTOs;
using LMS.Application.Features.LearnerDevices.Queries.GetAllLearnerDevices;
using LMS.Application.Features.LearnerDevices.Queries.GetLearnerDeviceById;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Admin · SubAdmin (per granted permission code)]
    /// Admin management for registered learner devices across all learners.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Admin.Devices.Base)]
    [Tags("Admin: Devices")]
    [RoleAuthorize]
    public class AdminDevicesController : BaseController
    {
        /// <summary>
        /// Get paginated registered devices across all learners with optional search and learner filter.
        /// </summary>
        [HttpGet(ApiRoutes.Admin.Devices.GetAll)]
        [RequirePermission(AdminPermission.LearnerDevicesRead)]
        [ProducesResponseType(typeof(ApiResponse<PagginatedResult<LearnerDeviceDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetAll(
            [FromQuery] GetAllLearnerDevicesQuery query,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(query, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Get a specific registered device by id.
        /// </summary>
        [HttpGet(ApiRoutes.Admin.Devices.GetById)]
        [RequirePermission(AdminPermission.LearnerDevicesRead)]
        [ProducesResponseType(typeof(ApiResponse<LearnerDeviceDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new GetLearnerDeviceByIdQuery { DeviceId = id },
                cancellationToken);
            return FromResult(result);
        }
    }
}
