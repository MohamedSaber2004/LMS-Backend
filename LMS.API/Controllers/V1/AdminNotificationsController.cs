using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.Notifications.Commands.CreateNotification;
using LMS.Application.Features.Notifications.DTOs;
using LMS.Application.Features.Notifications.Queries.Admin.GetAllNotificationsAdmin;
using LMS.Application.Features.Notifications.Queries.Admin.GetNotificationById;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Admin · SubAdmin (per granted permission code)]
    /// Admin management for broadcasting notifications and reviewing sent notification logs.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Admin.Notifications.Base)]
    [Tags("Admin: Notifications")]
    [RoleAuthorize(UserType.Admin, UserType.SubAdmin)]
    public class AdminNotificationsController : BaseController
    {
        /// <summary>
        /// Create and immediately send a notification to an audience or selected active users.
        /// </summary>
        [HttpPost(ApiRoutes.Admin.Notifications.Send)]
        [RequirePermission(AdminPermission.NotificationsAdd)]
        [ProducesResponseType(typeof(ApiResponse<CreateNotificationResponseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Send(
            [FromBody] CreateNotificationCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Get a paginated log of sent notifications with optional audience filter and title search.
        /// </summary>
        [HttpGet(ApiRoutes.Admin.Notifications.GetAll)]
        [RequirePermission(AdminPermission.NotificationsRead)]
        [ProducesResponseType(typeof(ApiResponse<PagginatedResult<AdminNotificationDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetAll(
            [FromQuery] GetAllNotificationsAdminQuery query,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(query, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Get detailed notification information including recipient, read, and unread counts.
        /// </summary>
        [HttpGet(ApiRoutes.Admin.Notifications.GetById)]
        [RequirePermission(AdminPermission.NotificationsRead)]
        [ProducesResponseType(typeof(ApiResponse<AdminNotificationDetailDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetNotificationByIdQuery { Id = id }, cancellationToken);
            return FromResult(result);
        }
    }
}
