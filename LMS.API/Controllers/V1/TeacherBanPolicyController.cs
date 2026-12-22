using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.InstructorBanPolicy.DTOs;
using LMS.Application.Features.InstructorBanPolicy.Queries.GetInstructorBanPolicy;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Instructor (Teacher)]
    /// Read-only access to the current instructor ban policy configuration.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Teacher.BanPolicy)]
    [Tags("Teacher: Ban policy")]
    [Authorize]
    [RoleAuthorize(UserType.Instructor)]
    public class TeacherBanPolicyController : BaseController
    {
        /// <summary>
        /// Get the current instructor ban policy (including <c>durationHours</c> and <c>autoBanEnabled</c>).
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<InstructorBanPolicyDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Get(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetInstructorBanPolicyQuery(), cancellationToken);
            return FromResult(result);
        }
    }
}
