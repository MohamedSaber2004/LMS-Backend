using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.Coupons.Commands.CreateCoupon;
using LMS.Application.Features.Coupons.Commands.DeleteCoupon;
using LMS.Application.Features.Coupons.Commands.UpdateCoupon;
using LMS.Application.Features.Coupons.DTOs;
using LMS.Application.Features.Coupons.Queries.GetCouponById;
using LMS.Application.Features.Coupons.Queries.GetCoupons;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Admin · SubAdmin (per granted permission code)]
    /// Admin management for discount coupons applicable to subscription plans.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Admin.Coupons.Base)]
    [Tags("Admin: Coupons")]
    [RoleAuthorize]
    public class AdminCouponsController : BaseController
    {
        /// <summary>
        /// Get a paginated and filtered list of coupons.
        /// </summary>
        [HttpGet(ApiRoutes.Admin.Coupons.GetAll)]
        [RequirePermission(AdminPermission.CouponsRead)]
        [ProducesResponseType(typeof(ApiResponse<PagginatedResult<CouponDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetAll(
            [FromQuery] GetCouponsQuery query,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(query, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Get detailed information of a coupon by ID, including usage history.
        /// </summary>
        [HttpGet(ApiRoutes.Admin.Coupons.GetById)]
        [RequirePermission(AdminPermission.CouponsRead)]
        [ProducesResponseType(typeof(ApiResponse<CouponDetailsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetCouponByIdQuery { Id = id }, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Create a new coupon.
        /// </summary>
        [HttpPost(ApiRoutes.Admin.Coupons.Add)]
        [RequirePermission(AdminPermission.CouponsAdd)]
        [ProducesResponseType(typeof(ApiResponse<CouponDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Add(
            [FromBody] CreateCouponCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Update an existing coupon.
        /// </summary>
        [HttpPut(ApiRoutes.Admin.Coupons.UpdateById)]
        [RequirePermission(AdminPermission.CouponsUpdate)]
        [ProducesResponseType(typeof(ApiResponse<CouponDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            [FromRoute] Guid id,
            [FromBody] UpdateCouponCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Soft delete an existing coupon.
        /// </summary>
        [HttpDelete(ApiRoutes.Admin.Coupons.DeleteById)]
        [RequirePermission(AdminPermission.CouponsDelete)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new DeleteCouponCommand { Id = id }, cancellationToken);
            return FromResult(result);
        }
    }
}
