using Asp.Versioning;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.Banners.DTOs;
using LMS.Application.Features.Banners.Queries.GetActiveBanners;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Public / Anonymous]
    /// Public read-only endpoints for fetching active promotional banners and ads.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Banners.Base)]
    [Tags("Banners (Public)")]
    public class BannersController : BaseController
    {
        /// <summary>
        /// Get all active banners.
        /// </summary>
        [HttpGet(ApiRoutes.Banners.GetAll)]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<BannerDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetActiveBanners(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetActiveBannersQuery(), cancellationToken);
            return FromResult(result);
        }
    }
}
