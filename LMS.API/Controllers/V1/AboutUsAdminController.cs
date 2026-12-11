using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.AboutUs.Commands.UpsertAboutUs;
using LMS.Application.Features.AboutUs.DTOs;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    [ApiVersion("1.0")]
    [Route(ApiRoutes.AboutUs.Base)]
    [Tags("Admin: About Us")]
    [Authorize]
    [RoleAuthorize(UserType.Admin)]
    public class AboutUsAdminController : BaseController
    {
        [HttpPut(ApiRoutes.AboutUs.Admin)]
        [ProducesResponseType(typeof(ApiResponse<AboutUsDetailsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Upsert(
            [FromBody] UpsertAboutUsCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }
    }
}
