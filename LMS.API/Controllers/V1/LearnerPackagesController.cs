using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.Packages.Commands.DisableAutoRenew;
using LMS.Application.Features.Packages.Commands.EnableAutoRenew;
using LMS.Application.Features.Packages.Commands.PurchasePackage;
using LMS.Application.Features.Packages.DTOs;
using LMS.Application.Features.Packages.Queries.GetCreditTransactions;
using LMS.Application.Features.Packages.Queries.GetMyPackages;
using LMS.Application.Features.Packages.Queries.GetPackageCatalog;
using LMS.Application.Features.Packages.Queries.GetLearnerWallet;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Learner / Public Guest]
    /// Student API for browsing available subscription plans, subscribing to a plan, and viewing the virtual sessions wallet balance.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Learner.Packages.Base)]
    [Tags("Learner: Packages")]
    public class LearnerPackagesController : BaseController
    {
        /// <summary>
        /// [Public / Student] Browse available subscription plan tiers (e.g. 4, 8, 12, 16 sessions) configured by admin.
        /// </summary>
        [HttpGet(ApiRoutes.Learner.Packages.AvailablePlans)]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<PackageCatalogItemDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCatalog(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetPackageCatalogQuery(), cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// [Student] Subscribe to a subscription plan (activates the fixed session quota in the student's wallet
        /// without upfront charge). Only one plan carries credit at a time: while the student still has hours left
        /// in a current plan, a new subscription is rejected until those hours are used up.
        /// </summary>
        [HttpPost(ApiRoutes.Learner.Packages.Subscribe)]
        [Authorize]
        [RoleAuthorize(UserType.Learner)]
        [ProducesResponseType(typeof(ApiResponse<LearnerPackageDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Purchase([FromBody] PurchasePackageCommand command, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// [Student] View student's virtual sessions wallet: total plan sessions, remaining sessions, full (50m) and half (25m) session counts, and free trial status.
        /// </summary>
        [HttpGet(ApiRoutes.Learner.Packages.Wallet)]
        [Authorize]
        [RoleAuthorize(UserType.Learner)]
        [ProducesResponseType(typeof(ApiResponse<LearnerSessionsWalletDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetWallet(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetLearnerWalletQuery(), cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// [Student] View student's detailed package subscription records and history. Requires student login.
        /// </summary>
        [HttpGet(ApiRoutes.Learner.Packages.MyBalances)]
        [Authorize]
        [RoleAuthorize(UserType.Learner)]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<LearnerPackageDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMyBalances([FromQuery] Guid? instructorId, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetMyPackagesQuery { InstructorId = instructorId }, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// [Student] Enable auto-renew for one of the student's non-expired packages.
        /// </summary>
        [HttpPost(ApiRoutes.Learner.Packages.EnableAutoRenew)]
        [Authorize]
        [RoleAuthorize(UserType.Learner)]
        [ProducesResponseType(typeof(ApiResponse<PackageAutoRenewStatusDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> EnableAutoRenew([FromRoute] Guid packageId, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new EnableAutoRenewCommand { PackageId = packageId }, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// [Student] Disable auto-renew for one of the student's packages.
        /// </summary>
        [HttpPost(ApiRoutes.Learner.Packages.DisableAutoRenew)]
        [Authorize]
        [RoleAuthorize(UserType.Learner)]
        [ProducesResponseType(typeof(ApiResponse<PackageAutoRenewStatusDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DisableAutoRenew([FromRoute] Guid packageId, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new DisableAutoRenewCommand { PackageId = packageId }, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// [Student] View paginated package credit transaction history for the current student.
        /// </summary>
        [HttpGet(ApiRoutes.Learner.Packages.Transactions)]
        [Authorize]
        [RoleAuthorize(UserType.Learner)]
        [ProducesResponseType(typeof(ApiResponse<PagginatedResult<PackageCreditTransactionDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCreditTransactions(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] Guid? packageId = null,
            [FromQuery] CreditTransactionType? type = null,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(new GetCreditTransactionsQuery
            {
                Page = page,
                PageSize = pageSize,
                PackageId = packageId,
                Type = type
            }, cancellationToken);
            return FromResult(result);
        }
    }
}

