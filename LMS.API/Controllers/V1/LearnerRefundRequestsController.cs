using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.Refunds.Commands.CreateRefundRequest;
using LMS.Application.Features.Refunds.DTOs;
using LMS.Application.Features.Refunds.Queries.GetLearnerRefundRequests;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Learner]
    /// Student API for submitting and viewing manual refund requests for purchased packages.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Learner.RefundRequests.Base)]
    [Tags("Learner: Refund Requests")]
    [Authorize]
    [RoleAuthorize(UserType.Learner)]
    public class LearnerRefundRequestsController : BaseController
    {
        /// <summary>
        /// [Student] Submit a manual refund request for one of the student's packages.
        /// </summary>
        [HttpPost(ApiRoutes.Learner.RefundRequests.Create)]
        [ProducesResponseType(typeof(ApiResponse<RefundRequestDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create(
            [FromBody] CreateRefundRequestCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// [Student] List the current student's manual refund requests.
        /// </summary>
        [HttpGet(ApiRoutes.Learner.RefundRequests.GetMy)]
        [ProducesResponseType(typeof(ApiResponse<PagginatedResult<RefundRequestDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMy(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetLearnerRefundRequestsQuery { Page = page, PageSize = pageSize },
                cancellationToken);
            return FromResult(result);
        }
    }
}
