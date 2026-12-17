using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.TrialPeriods.Commands.Admin.AddTrialPeriod;
using LMS.Application.Features.TrialPeriods.Commands.Admin.DeleteTrialPeriod;
using LMS.Application.Features.TrialPeriods.Commands.Admin.UpdateTrialPeriod;
using LMS.Application.Features.TrialPeriods.DTOs;
using LMS.Application.Features.TrialPeriods.Queries.GetTrialPeriods;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Admin · SubAdmin (per granted permission code)]
    /// Admin control of the free-trial windows. Every learner gets the period's session count
    /// while the window is live; no window means no free trials.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Admin.TrialPeriods.Base)]
    [Tags("Admin: Trial periods")]
    [RoleAuthorize]
    public class AdminTrialPeriodsController : BaseController
    {
        /// <summary>
        /// List every trial window, newest first. <c>isCurrent</c> marks the window that applies
        /// to learners right now.
        /// </summary>
        [HttpGet(ApiRoutes.Admin.TrialPeriods.GetAll)]
        [RequirePermission(AdminPermission.TrialPeriodsRead)]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<TrialPeriodDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetTrialPeriodsQuery(), cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Open a new trial window. Each learner may book <c>sessionsPerLearner</c> free one-to-one
        /// trials whose booking falls inside the window. Windows of the same admin may not overlap.
        /// Dates are UTC instants and <c>endsAtUtc</c> must be after <c>startsAtUtc</c>.
        /// </summary>
        [HttpPost(ApiRoutes.Admin.TrialPeriods.Add)]
        [RequirePermission(AdminPermission.TrialPeriodsAdd)]
        [ProducesResponseType(typeof(ApiResponse<TrialPeriodDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Add(
            [FromBody] AddTrialPeriodCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Change a window's name, dates, session count or visibility. Deactivating a window stops
        /// it applying immediately; trials already booked inside it stay as they are.
        /// </summary>
        [HttpPut(ApiRoutes.Admin.TrialPeriods.UpdateById)]
        [RequirePermission(AdminPermission.TrialPeriodsUpdate)]
        [ProducesResponseType(typeof(ApiResponse<TrialPeriodDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            [FromRoute] Guid id,
            [FromBody] UpdateTrialPeriodCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Permanently remove a window; the row is deleted, not hidden. Trials already booked
        /// inside it keep their place; only future availability of free trials is affected.
        /// </summary>
        [HttpDelete(ApiRoutes.Admin.TrialPeriods.DeleteById)]
        [RequirePermission(AdminPermission.TrialPeriodsDelete)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new DeleteTrialPeriodCommand { Id = id }, cancellationToken);
            return FromResult(result);
        }
    }
}
