using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.Subscriptions.Commands.SubscribeToPlan;
using LMS.Application.Features.Subscriptions.DTOs;
using LMS.Application.Features.Subscriptions.Queries.GetActiveSubscriptionPlans;
using LMS.Application.Features.Subscriptions.Queries.GetMySubscriptions;
using LMS.Application.Features.Subscriptions.Queries.ValidateCoupon;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Learner / Public Guest for plan browsing]
    /// Monthly per-course-category subscriptions. A subscription unlocks that category's
    /// recorded courses and books for its full period; renewing the same plan extends it.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Learner.Subscriptions.Base)]
    [Tags("Learner: Subscriptions")]
    public class LearnerSubscriptionsController : BaseController
    {
        /// <summary>
        /// [Public / Student] Browse the active subscription plans (one per course category)
        /// with price, duration and the features each plan unlocks.
        /// </summary>
        [HttpGet(ApiRoutes.Learner.Subscriptions.Plans)]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<SubscriptionPlanDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPlans(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetActiveSubscriptionPlansQuery(), cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// [Student] Validate a coupon code for a specific subscription plan.
        /// Returns the discount amount and final calculated price.
        /// </summary>
        [HttpGet(ApiRoutes.Learner.Subscriptions.ValidateCoupon)]
        [Authorize]
        [RoleAuthorize(UserType.Learner)]
        [ProducesResponseType(typeof(ApiResponse<CouponValidationResultDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ValidateCoupon(
            [FromQuery] ValidateCouponQuery query,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(query, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// [Student] Validate a coupon code for a specific subscription plan via request body.
        /// Returns the discount amount and final calculated price.
        /// </summary>
        [HttpPost(ApiRoutes.Learner.Subscriptions.ValidateCoupon)]
        [Authorize]
        [RoleAuthorize(UserType.Learner)]
        [ProducesResponseType(typeof(ApiResponse<CouponValidationResultDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ValidateCouponPost(
            [FromBody] ValidateCouponQuery query,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(query, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// [Student] Activate the subscription for the plan's course category. Subscribing again
        /// while the same plan is still running extends its end date by the plan duration and
        /// returns 200; a first subscription returns 201. Optionally accepts a coupon code to apply
        /// a discount to the subscription price.
        /// </summary>
        [HttpPost(ApiRoutes.Learner.Subscriptions.Subscribe)]
        [Authorize]
        [RoleAuthorize(UserType.Learner)]
        [ProducesResponseType(typeof(ApiResponse<LearnerSubscriptionDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<LearnerSubscriptionDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Subscribe(
            [FromBody] SubscribeToPlanCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// [Student] View your subscriptions, newest first, with the period, live status and the
        /// features each plan carries.
        /// </summary>
        [HttpGet(ApiRoutes.Learner.Subscriptions.My)]
        [Authorize]
        [RoleAuthorize(UserType.Learner)]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<LearnerSubscriptionDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMine(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetMySubscriptionsQuery(), cancellationToken);
            return FromResult(result);
        }
    }
}
