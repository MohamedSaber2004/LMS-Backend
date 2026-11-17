using Asp.Versioning;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.Policies.DTOs;
using LMS.Application.Features.Policies.Queries.GetPolicy;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Public]
    /// Read-only access to the policies shown in the learner and instructor apps.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Policies.Base)]
    [Tags("Policies (Public)")]
    public class PoliciesController : BaseController
    {
        /// <summary>
        /// Get the published terms and conditions with every section in the order the admin wrote
        /// them. No sign-in is required. Answers 404 while no content has been saved yet.
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet(ApiRoutes.Policies.Terms)]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<PolicyDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTerms(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new GetPolicyQuery { Type = PolicyType.Terms },
                cancellationToken);

            return FromResult(result);
        }

        /// <summary>
        /// Get the published privacy policy with every section in the order the admin wrote them.
        /// No sign-in is required. Answers 404 while no content has been saved yet.
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet(ApiRoutes.Policies.Privacy)]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<PolicyDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetPrivacy(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new GetPolicyQuery { Type = PolicyType.Privacy },
                cancellationToken);

            return FromResult(result);
        }

        /// <summary>
        /// Get the published refund policy with every section in the order the admin wrote them.
        /// No sign-in is required. Answers 404 while no content has been saved yet.
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet(ApiRoutes.Policies.Refund)]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<PolicyDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetRefund(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new GetPolicyQuery { Type = PolicyType.Refund },
                cancellationToken);

            return FromResult(result);
        }
    }
}
