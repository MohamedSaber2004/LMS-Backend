using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.Sessions.Commands.WithdrawReschedule;
using LMS.Application.Features.Sessions.DTOs;
using LMS.Application.Features.Sessions.Queries.GetLearnerRescheduleRequests;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Learner]
    /// Reschedule requests that involve the calling student's seats: list them, and answer or withdraw them.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Learner.RescheduleRequests.Base)]
    [Tags("Learner: Reschedule Requests")]
    [Authorize]
    [RoleAuthorize(UserType.Learner)]
    public class LearnerRescheduleRequestsController : BaseController
    {
        /// <summary>
        /// List the reschedule requests on the sessions the calling student holds a seat on, with an optional
        /// status filter (defaults to pending). Each row says who proposed the move.
        /// </summary>
        /// <param name="query"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet(ApiRoutes.Learner.RescheduleRequests.GetAll)]
        [ProducesResponseType(typeof(ApiResponse<PagginatedResult<LearnerRescheduleRequestDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetMine(
            [FromQuery] GetLearnerRescheduleRequestsQuery query,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(query, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Withdraw a pending reschedule request that the calling student proposed.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost(ApiRoutes.Learner.RescheduleRequests.Withdraw)]
        [ProducesResponseType(typeof(ApiResponse<RescheduleRequestDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Withdraw(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new WithdrawRescheduleRequestCommand { Id = id }, cancellationToken);
            return FromResult(result);
        }
    }
}
