using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.Policies.DTOs;
using LMS.Application.Features.Policies.Queries.GetPolicy;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Learner (for learner policies) · Instructor (for instructor policies)]
    /// Role-protected access to the policies shown in the learner and instructor dashboards.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Policies.Base)]
    [Tags("Policies (Dashboard)")]
    public class PoliciesController : BaseController
    {
        [HttpGet(ApiRoutes.Policies.Terms)]
        [RoleAuthorize(UserType.Learner)]
        [ProducesResponseType(typeof(ApiResponse<PolicyDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTerms(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new GetPolicyQuery { Type = PolicyType.Terms, Audience = PolicyAudience.Learner },
                cancellationToken);

            return FromResult(result);
        }

        [HttpGet(ApiRoutes.Policies.Privacy)]
        [RoleAuthorize(UserType.Learner)]
        [ProducesResponseType(typeof(ApiResponse<PolicyDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetPrivacy(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new GetPolicyQuery { Type = PolicyType.Privacy, Audience = PolicyAudience.Learner },
                cancellationToken);

            return FromResult(result);
        }

        [HttpGet(ApiRoutes.Policies.Refund)]
        [RoleAuthorize(UserType.Learner)]
        [ProducesResponseType(typeof(ApiResponse<PolicyDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetRefund(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new GetPolicyQuery { Type = PolicyType.Refund, Audience = PolicyAudience.Learner },
                cancellationToken);

            return FromResult(result);
        }

        [HttpGet("instructor/" + ApiRoutes.Policies.Terms)]
        [RoleAuthorize(UserType.Instructor)]
        [ProducesResponseType(typeof(ApiResponse<PolicyDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetInstructorTerms(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new GetPolicyQuery { Type = PolicyType.Terms, Audience = PolicyAudience.Instructor },
                cancellationToken);

            return FromResult(result);
        }

        [HttpGet("instructor/" + ApiRoutes.Policies.Privacy)]
        [RoleAuthorize(UserType.Instructor)]
        [ProducesResponseType(typeof(ApiResponse<PolicyDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetInstructorPrivacy(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new GetPolicyQuery { Type = PolicyType.Privacy, Audience = PolicyAudience.Instructor },
                cancellationToken);

            return FromResult(result);
        }

        [HttpGet("instructor/" + ApiRoutes.Policies.Refund)]
        [RoleAuthorize(UserType.Instructor)]
        [ProducesResponseType(typeof(ApiResponse<PolicyDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetInstructorRefund(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new GetPolicyQuery { Type = PolicyType.Refund, Audience = PolicyAudience.Instructor },
                cancellationToken);

            return FromResult(result);
        }
    }
}
