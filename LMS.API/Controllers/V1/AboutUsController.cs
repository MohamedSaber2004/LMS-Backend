using Asp.Versioning;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.AboutUs.DTOs;
using LMS.Application.Features.AboutUs.Queries.GetAboutUsDetails;
using LMS.Application.Features.AboutUs.Queries.GetAboutUsSummary;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    [ApiVersion("1.0")]
    [Route(ApiRoutes.AboutUs.Base)]
    [Tags("About Us (Public)")]
    public class AboutUsController : BaseController
    {
        [HttpGet(ApiRoutes.AboutUs.Summary)]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<AboutUsSummaryDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetSummary(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetAboutUsSummaryQuery(), cancellationToken);
            return FromResult(result);
        }

        [HttpGet(ApiRoutes.AboutUs.Details)]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<AboutUsDetailsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetDetails(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetAboutUsDetailsQuery(), cancellationToken);
            return FromResult(result);
        }
    }
}

