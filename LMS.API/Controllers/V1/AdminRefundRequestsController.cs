using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.Refunds.Commands.ApproveRefundRequest;
using LMS.Application.Features.Refunds.Commands.RejectRefundRequest;
using LMS.Application.Features.Refunds.DTOs;
using LMS.Application.Features.Refunds.Queries.GetAdminRefundRequestById;
using LMS.Application.Features.Refunds.Queries.GetAdminRefundRequests;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Admin · SubAdmin (per granted permission code)]
    /// Admin management of manual package refund requests.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Admin.RefundRequests.Base)]
    [Tags("Admin: Refund Requests")]
    [RoleAuthorize]
    public class AdminRefundRequestsController : BaseController
    {
        /// <summary>
        /// [Admin] List all manual refund requests with optional status, eligibility, and learner filters.
        /// </summary>
        [HttpGet(ApiRoutes.Admin.RefundRequests.GetAll)]
        [RequirePermission(AdminPermission.FinancesRead)]
        [ProducesResponseType(typeof(ApiResponse<PagginatedResult<RefundRequestDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(
            [FromQuery] GetAdminRefundRequestsQuery query,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(query, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// [Admin] Get a single manual refund request by ID.
        /// </summary>
        [HttpGet(ApiRoutes.Admin.RefundRequests.GetById)]
        [RequirePermission(AdminPermission.FinancesRead)]
        [ProducesResponseType(typeof(ApiResponse<RefundRequestDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetAdminRefundRequestByIdQuery { Id = id }, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// [Admin] Approve a pending manual refund request, deactivate/zero the package, and record an adjustment transaction.
        /// </summary>
        [HttpPost(ApiRoutes.Admin.RefundRequests.Approve)]
        [RequirePermission(AdminPermission.PackagesUpdate)]
        [ProducesResponseType(typeof(ApiResponse<RefundRequestDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Approve(
            [FromRoute] Guid id,
            [FromBody] ApproveRefundRequestCommand command,
            CancellationToken cancellationToken)
        {
            command.RefundRequestId = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// [Admin] Reject a pending manual refund request with required decision notes.
        /// </summary>
        [HttpPost(ApiRoutes.Admin.RefundRequests.Reject)]
        [RequirePermission(AdminPermission.PackagesUpdate)]
        [ProducesResponseType(typeof(ApiResponse<RefundRequestDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Reject(
            [FromRoute] Guid id,
            [FromBody] RejectRefundRequestCommand command,
            CancellationToken cancellationToken)
        {
            command.RefundRequestId = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }
    }
}
