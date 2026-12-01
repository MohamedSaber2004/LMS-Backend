using Asp.Versioning;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.Notifications.Commands.MarkAllAsRead;
using LMS.Application.Features.Notifications.Commands.MarkAsRead;
using LMS.Application.Features.Notifications.Commands.RegisterFcmToken;
using LMS.Application.Features.Notifications.DTOs;
using LMS.Application.Features.Notifications.Queries.GetMyNotifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Authenticated Users (Admin · SubAdmin · Instructor · Learner)]
    /// User notifications inbox and read-status endpoints. Realtime updates arrive on /hubs/notifications.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Notifications.Base)]
    [Tags("Notifications")]
    [Authorize]
    public class NotificationsController : BaseController
    {
        /// <summary>
        /// Get the current user's notification inbox, unread badge count, and available write actions.
        /// </summary>
        [HttpGet(ApiRoutes.Notifications.GetMy)]
        [ProducesResponseType(typeof(ApiResponse<MyNotificationsResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetMy(
            [FromQuery] GetMyNotificationsQuery query,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(query, cancellationToken);

            if (result.Data is not null)
            {
                result.Data.Actions = BuildActions();
            }

            return FromResult(result);
        }

        /// <summary>
        /// Mark a single notification as read for the current user (idempotent).
        /// </summary>
        [HttpPost(ApiRoutes.Notifications.MarkAsRead)]
        [ProducesResponseType(typeof(ApiResponse<MarkNotificationReadResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> MarkAsRead(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new MarkAsReadCommand { NotificationId = id }, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Mark all unread notifications as read for the current user (idempotent).
        /// </summary>
        [HttpPost(ApiRoutes.Notifications.MarkAllAsRead)]
        [ProducesResponseType(typeof(ApiResponse<MarkAllNotificationsReadResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> MarkAllAsRead(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new MarkAllAsReadCommand(), cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Register or refresh the current user's FCM device token (also accepted directly during login).
        /// </summary>
        [HttpPost(ApiRoutes.Notifications.DeviceToken)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> RegisterDeviceToken(
            [FromBody] RegisterFcmTokenCommand command,
            CancellationToken cancellationToken)
        {
            command.DeviceId = Request.Headers["X-Device-Id"].FirstOrDefault()?.Trim();
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        private static Dictionary<string, NotificationActionDto> BuildActions() => new()
        {
            ["markAsRead"] = Action("POST", Route(ApiRoutes.Notifications.Base, ApiRoutes.Notifications.MarkAsRead, "notificationId")),
            ["markAllAsRead"] = Action("POST", Route(ApiRoutes.Notifications.Base, ApiRoutes.Notifications.MarkAllAsRead))
        };

        private static NotificationActionDto Action(string method, string url) => new()
        {
            Method = method,
            Url = url
        };

        private static string Route(string baseRoute, string route, string? parameterName = null)
        {
            var url = $"/{baseRoute}/{route}"
                .TrimEnd('/')
                .Replace("{version:apiVersion}", "1", StringComparison.Ordinal);

            if (parameterName is null)
            {
                return url;
            }

            return url.Replace("{id:guid}", $"{{{parameterName}}}", StringComparison.Ordinal);
        }
    }
}
