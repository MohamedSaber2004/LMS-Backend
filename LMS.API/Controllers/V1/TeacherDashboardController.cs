using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.TeacherDashboard.DTOs;
using LMS.Application.Features.TeacherDashboard.Queries.GetDashboardOverview;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Instructor (Teacher)]
    /// Instructor dashboard counts overview mirroring the admin overview: revenue, wallet, packages, sessions, students, and ratings.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Teacher.Dashboard.Base)]
    [Tags("Teacher: Dashboard")]
    [Authorize]
    [RoleAuthorize(UserType.Instructor)]
    public class TeacherDashboardController : BaseController
    {
        /// <summary>
        /// Get instructor dashboard counts overview (revenue, wallet balances, packages, sessions, students, ratings).
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns>Dashboard counts data.</returns>
        [HttpGet(ApiRoutes.Teacher.Dashboard.Overview)]
        [ProducesResponseType(typeof(ApiResponse<InstructorDashboardOverviewDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetOverview(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetDashboardOverviewQuery(), cancellationToken);
            return FromResult(result);
        }
    }
}