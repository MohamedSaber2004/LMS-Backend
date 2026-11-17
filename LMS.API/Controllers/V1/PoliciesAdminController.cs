using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.Policies.Commands.Admin.UpdatePolicy;
using LMS.Application.Features.Policies.DTOs;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Admin · SubAdmin (per granted permission code)]
    /// Admin management of the published policies.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Policies.Base)]
    [Tags("Admin: Policies")]
    [RoleAuthorize(UserType.Admin, UserType.SubAdmin)]
    public class PoliciesAdminController : BaseController
    {
        /// <summary>
        /// Replace the whole terms and conditions document: the title and the ordered sections.
        /// Sections are returned in the order sent, and the update timestamp feeds the app's
        /// "last updated" label. Creates the document if none has been saved yet.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPut(ApiRoutes.Policies.AdminTerms)]
        [RequirePermission(AdminPermission.PoliciesUpdate)]
        [ProducesResponseType(typeof(ApiResponse<PolicyDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> UpdateTerms(
            [FromBody] UpdatePolicyCommand command,
            CancellationToken cancellationToken)
        {
            command.Type = PolicyType.Terms;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Replace the whole privacy policy document: the title and the ordered sections.
        /// Sections are returned in the order sent, and the update timestamp feeds the app's
        /// "last updated" label. Creates the document if none has been saved yet.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPut(ApiRoutes.Policies.AdminPrivacy)]
        [RequirePermission(AdminPermission.PoliciesUpdate)]
        [ProducesResponseType(typeof(ApiResponse<PolicyDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> UpdatePrivacy(
            [FromBody] UpdatePolicyCommand command,
            CancellationToken cancellationToken)
        {
            command.Type = PolicyType.Privacy;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Replace the whole refund policy document: the title and the ordered sections.
        /// Sections are returned in the order sent, and the update timestamp feeds the app's
        /// "last updated" label. Creates the document if none has been saved yet.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPut(ApiRoutes.Policies.AdminRefund)]
        [RequirePermission(AdminPermission.PoliciesUpdate)]
        [ProducesResponseType(typeof(ApiResponse<PolicyDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> UpdateRefund(
            [FromBody] UpdatePolicyCommand command,
            CancellationToken cancellationToken)
        {
            command.Type = PolicyType.Refund;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }
    }
}
