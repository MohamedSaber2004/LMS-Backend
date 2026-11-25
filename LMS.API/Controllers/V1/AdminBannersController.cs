using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.Banners.Commands.AddBanner;
using LMS.Application.Features.Banners.Commands.DeleteBanner;
using LMS.Application.Features.Banners.Commands.ToggleBannerStatus;
using LMS.Application.Features.Banners.Commands.UpdateBanner;
using LMS.Application.Features.Banners.DTOs;
using LMS.Application.Features.Banners.Queries.GetAllBannersAdmin;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Admin · SubAdmin (with Banners permissions)]
    /// Manage promotional banners and custom ads (create, edit, toggle status, delete).
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Banners.AdminBase)]
    [Tags("Admin: Banners")]
    [RoleAuthorize]
    public class AdminBannersController : BaseController
    {
        /// <summary>
        /// Get all banners for administration, with optional active status filter.
        /// </summary>
        [HttpGet(ApiRoutes.Banners.GetAll)]
        [RequirePermission(AdminPermission.BannersRead)]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<BannerDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllBanners(
            [FromQuery] bool? isActive,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetAllBannersAdminQuery(isActive), cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Create a new promotional banner or ad.
        /// </summary>
        [HttpPost(ApiRoutes.Banners.Create)]
        [RequirePermission(AdminPermission.BannersAdd)]
        [ProducesResponseType(typeof(ApiResponse<BannerDto>), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateBanner([FromBody] AddBannerCommand command, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Update an existing promotional banner or ad.
        /// </summary>
        [HttpPut(ApiRoutes.Banners.Update)]
        [RequirePermission(AdminPermission.BannersUpdate)]
        [ProducesResponseType(typeof(ApiResponse<BannerDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateBanner(
            [FromRoute] Guid id,
            [FromBody] UpdateBannerCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Toggle active/inactive status of a banner.
        /// </summary>
        [HttpPost(ApiRoutes.Banners.ToggleStatus)]
        [RequirePermission(AdminPermission.BannersUpdate)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ToggleStatus([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new ToggleBannerStatusCommand(id), cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Soft delete a banner.
        /// </summary>
        [HttpDelete(ApiRoutes.Banners.Delete)]
        [RequirePermission(AdminPermission.BannersDelete)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteBanner([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new DeleteBannerCommand(id), cancellationToken);
            return FromResult(result);
        }
    }
}
