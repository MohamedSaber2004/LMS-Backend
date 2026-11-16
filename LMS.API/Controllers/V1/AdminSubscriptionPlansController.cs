using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.Subscriptions.Commands.Admin.AddSubscriptionPlan;
using LMS.Application.Features.Subscriptions.Commands.Admin.DeleteSubscriptionPlan;
using LMS.Application.Features.Subscriptions.Commands.Admin.UpdateSubscriptionPlan;
using LMS.Application.Features.Subscriptions.DTOs;
using LMS.Application.Features.Subscriptions.Queries.GetSubscriptionPlans;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Admin · SubAdmin (per granted permission code)]
    /// Admin control of the per-category monthly subscription plans that unlock a category's
    /// recorded courses, books, quizzes, AI agent and device count.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Admin.SubscriptionPlans.Base)]
    [Tags("Admin: Subscription plans")]
    [RoleAuthorize]
    public class AdminSubscriptionPlansController : BaseController
    {
        /// <summary>
        /// List every subscription plan, newest first, with its course category name.
        /// </summary>
        [HttpGet(ApiRoutes.Admin.SubscriptionPlans.GetAll)]
        [RequirePermission(AdminPermission.SubscriptionsRead)]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<SubscriptionPlanDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetSubscriptionPlansQuery(), cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Create the monthly plan for a course category. Only one plan per category is allowed.
        /// <c>durationDays</c> defaults to 30; book/quiz/AI flags and <c>deviceLimit</c> describe
        /// everything the subscription unlocks.
        /// </summary>
        [HttpPost(ApiRoutes.Admin.SubscriptionPlans.Add)]
        [RequirePermission(AdminPermission.SubscriptionsAdd)]
        [ProducesResponseType(typeof(ApiResponse<SubscriptionPlanDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Add(
            [FromBody] AddSubscriptionPlanCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Change a plan's category, price, duration, feature flags, device limit or visibility.
        /// Deactivating a plan hides it from learners; existing subscriptions keep their dates.
        /// </summary>
        [HttpPut(ApiRoutes.Admin.SubscriptionPlans.UpdateById)]
        [RequirePermission(AdminPermission.SubscriptionsUpdate)]
        [ProducesResponseType(typeof(ApiResponse<SubscriptionPlanDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            [FromRoute] Guid id,
            [FromBody] UpdateSubscriptionPlanCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Permanently remove a plan. The row is deleted, not hidden; deletion is rejected while
        /// any learner subscription still references the plan.
        /// </summary>
        [HttpDelete(ApiRoutes.Admin.SubscriptionPlans.DeleteById)]
        [RequirePermission(AdminPermission.SubscriptionsDelete)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new DeleteSubscriptionPlanCommand { Id = id }, cancellationToken);
            return FromResult(result);
        }
    }
}
