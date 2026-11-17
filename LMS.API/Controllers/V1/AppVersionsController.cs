using Asp.Versioning;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.AppVersions.DTOs;
using LMS.Application.Features.AppVersions.Queries.GetAppVersions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Public]
    /// Version checks used by the mobile apps to decide between a normal and a forced update.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.AppVersions.Base)]
    [Tags("App Versions (Public)")]
    public class AppVersionsController : BaseController
    {
        /// <summary>
        /// Get the latest and minimum supported version for Android and iOS.
        /// No sign-in is required. Returns 1.0.0 for a platform until an admin sets a version.
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<AppVersionsDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAppVersions(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetAppVersionsQuery(), cancellationToken);
            return FromResult(result);
        }
    }
}
