using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.Wallet.Commands.CompleteWithdrawal;
using LMS.Application.Features.Wallet.Commands.CreatePayoutMethod;
using LMS.Application.Features.Wallet.Commands.FailWithdrawal;
using LMS.Application.Features.Wallet.Commands.MarkWithdrawalUnderReview;
using LMS.Application.Features.Wallet.Commands.RejectWithdrawal;
using LMS.Application.Features.Wallet.Commands.TogglePayoutMethod;
using LMS.Application.Features.Wallet.DTOs;
using LMS.Application.Features.Wallet.Queries.GetAdminFinancialsOverview;
using LMS.Application.Features.Wallet.Queries.GetAdminPayoutMethods;
using LMS.Application.Features.Wallet.Queries.GetAdminWithdrawals;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Admin · SubAdmin (per granted permission code)]
    /// Financial and operational KPIs overview for platform administrators (turnover, CCR commission, liability).
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Admin.Finances.Base)]
    [Tags("Admin: Finances & Overview")]
    [RoleAuthorize]
    public class AdminFinancesController : BaseController
    {
        /// <summary>
        /// Get high-level financial overview: gross turnover, platform commission collected, teacher balances, and liability.
        /// </summary>
        [HttpGet(ApiRoutes.Admin.Finances.Overview)]
        [RequirePermission(AdminPermission.FinancesRead)]
        [ProducesResponseType(typeof(ApiResponse<AdminFinancialOverviewDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetOverview(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetAdminFinancialsOverviewQuery(), cancellationToken);
            return FromResult(result);
        }

        [HttpGet(ApiRoutes.Admin.Finances.PayoutMethods)]
        [RequirePermission(AdminPermission.FinancesRead)]
        [ProducesResponseType(typeof(ApiResponse<List<AdminPayoutMethodDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPayoutMethods(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetAdminPayoutMethodsQuery(), cancellationToken);
            return FromResult(result);
        }

        [HttpPost(ApiRoutes.Admin.Finances.PayoutMethods)]
        [RequirePermission(AdminPermission.FinancesRead)]
        [ProducesResponseType(typeof(ApiResponse<AdminPayoutMethodDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> CreatePayoutMethod([FromBody] CreatePayoutMethodCommand command, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        [HttpPatch(ApiRoutes.Admin.Finances.TogglePayoutMethod)]
        [RequirePermission(AdminPermission.FinancesRead)]
        [ProducesResponseType(typeof(ApiResponse<AdminPayoutMethodDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> TogglePayoutMethod(Guid id, [FromQuery] bool? isActive, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new TogglePayoutMethodCommand { Id = id, IsActive = isActive }, cancellationToken);
            return FromResult(result);
        }

        [HttpGet(ApiRoutes.Admin.Finances.Withdrawals)]
        [RequirePermission(AdminPermission.FinancesRead)]
        [ProducesResponseType(typeof(ApiResponse<List<AdminWithdrawalRequestDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetWithdrawals([FromQuery] WithdrawalRequestStatus? status, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetAdminWithdrawalsQuery { Status = status }, cancellationToken);
            return FromResult(result);
        }

        [HttpPost(ApiRoutes.Admin.Finances.WithdrawalUnderReview)]
        [RequirePermission(AdminPermission.FinancesRead)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        public async Task<IActionResult> MarkWithdrawalUnderReview(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new MarkWithdrawalUnderReviewCommand { Id = id }, cancellationToken);
            return FromResult(result);
        }

        [HttpPost(ApiRoutes.Admin.Finances.WithdrawalComplete)]
        [RequirePermission(AdminPermission.FinancesRead)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        public async Task<IActionResult> CompleteWithdrawal(Guid id, [FromBody] CompleteWithdrawalCommand command, CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        [HttpPost(ApiRoutes.Admin.Finances.WithdrawalReject)]
        [RequirePermission(AdminPermission.FinancesRead)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        public async Task<IActionResult> RejectWithdrawal(Guid id, [FromBody] RejectWithdrawalCommand command, CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        [HttpPost(ApiRoutes.Admin.Finances.WithdrawalFail)]
        [RequirePermission(AdminPermission.FinancesRead)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        public async Task<IActionResult> FailWithdrawal(Guid id, [FromBody] FailWithdrawalCommand command, CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }
    }
}
