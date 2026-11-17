using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.AppVersions.Commands.Admin.UpdateAppVersions;
using LMS.Application.Features.AppVersions.DTOs;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Admin · SubAdmin (per granted permission code)]
    /// Admin management of the mobile app version requirements.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.AppVersions.Base)]
    [Tags("Admin: App Versions")]
    [RoleAuthorize(UserType.Admin, UserType.SubAdmin)]
    public class AppVersionsAdminController : BaseController
    {
        /// <summary>
        /// Replace the version requirements for Android and iOS: the latest version and the
        /// minimum supported version the app must be on before it can keep running.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPut(ApiRoutes.AppVersions.Admin)]
        [RequirePermission(AdminPermission.AppVersionsUpdate)]
        [ProducesResponseType(typeof(ApiResponse<AppVersionsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> UpdateAppVersions(
            [FromBody] UpdateAppVersionsCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }
    }
}
