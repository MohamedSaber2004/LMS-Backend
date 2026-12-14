using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.LiveClasses.Commands.EndLiveClass;
using LMS.Application.Features.LiveClasses.Commands.JoinLiveClass;
using LMS.Application.Features.LiveClasses.Commands.LeaveLiveClass;
using LMS.Application.Features.LiveClasses.Commands.RefreshToken;
using LMS.Application.Features.LiveClasses.Commands.SendLiveChatMessage;
using LMS.Application.Features.LiveClasses.Commands.StartLiveClass;
using LMS.Application.Features.LiveClasses.DTOs;
using LMS.Application.Features.LiveClasses.Queries.GetLiveChatMessages;
using LMS.Application.Features.LiveClasses.Queries.GetLiveClassConfig;
using LMS.Application.Features.LiveClasses.Queries.GetLiveClassSession;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Public (live class config) · Instructor (start, end) · Instructor and Learner (join, leave, session state, token)]
    /// Real time classroom entry points: minting the room token and driving the room lifecycle.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.LiveClasses.Base)]
    [Tags("Live Classes")]
    [Authorize]
    public class LiveClassesController : BaseController
    {
        /// <summary>
        /// Get live class provider configuration parameters (server URL, enabled status, join lead time).
        /// </summary>
        [HttpGet(ApiRoutes.LiveClasses.Config)]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<LiveClassConfigDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetConfig(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetLiveClassConfigQuery(), cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Start the live class room and acquire a publisher access token (Instructor only).
        /// </summary>
        [HttpPost(ApiRoutes.LiveClasses.Start)]
        [RoleAuthorize(UserType.Instructor)]
        [ProducesResponseType(typeof(ApiResponse<LiveClassTokenDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Start(
            [FromRoute] Guid sessionId,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new StartLiveClassCommand(sessionId), cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Join an ongoing or upcoming live class and acquire an access token (Instructor or Learner).
        /// </summary>
        [HttpPost(ApiRoutes.LiveClasses.Join)]
        [RoleAuthorize(UserType.Instructor, UserType.Learner)]
        [ProducesResponseType(typeof(ApiResponse<LiveClassTokenDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Join(
            [FromRoute] Guid sessionId,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new JoinLiveClassCommand(sessionId), cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Leave a live class session and record exit timestamp.
        /// </summary>
        [HttpPost(ApiRoutes.LiveClasses.Leave)]
        [RoleAuthorize(UserType.Instructor, UserType.Learner)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Leave(
            [FromRoute] Guid sessionId,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new LeaveLiveClassCommand(sessionId), cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// End the live class room permanently and close all participant records (Instructor only).
        /// </summary>
        [HttpPost(ApiRoutes.LiveClasses.End)]
        [RoleAuthorize(UserType.Instructor)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> End(
            [FromRoute] Guid sessionId,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new EndLiveClassCommand(sessionId), cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Get detailed live class session status, active participants, and join permissions.
        /// </summary>
        [HttpGet(ApiRoutes.LiveClasses.GetSession)]
        [RoleAuthorize(UserType.Instructor, UserType.Learner)]
        [ProducesResponseType(typeof(ApiResponse<LiveClassDetailsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetSession(
            [FromRoute] Guid sessionId,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetLiveClassSessionQuery(sessionId), cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Refresh the RTC access token during a live call before expiration.
        /// </summary>
        [HttpPost(ApiRoutes.LiveClasses.Token)]
        [RoleAuthorize(UserType.Instructor, UserType.Learner)]
        [ProducesResponseType(typeof(ApiResponse<RefreshTokenDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RefreshToken(
            [FromRoute] Guid sessionId,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new RefreshTokenCommand(sessionId), cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Get chat history for a live class session.
        /// </summary>
        [HttpGet(ApiRoutes.LiveClasses.Chat)]
        [RoleAuthorize(UserType.Instructor, UserType.Learner)]
        [ProducesResponseType(typeof(ApiResponse<List<LiveChatMessageDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetChatMessages(
            [FromRoute] Guid sessionId,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetLiveChatMessagesQuery(sessionId), cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Save a live class chat message (text or media) to history.
        /// </summary>
        [HttpPost(ApiRoutes.LiveClasses.Chat)]
        [RoleAuthorize(UserType.Instructor, UserType.Learner)]
        [ProducesResponseType(typeof(ApiResponse<LiveChatMessageDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SendChatMessage(
            [FromRoute] Guid sessionId,
            [FromBody] SendLiveChatRequest request,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new SendLiveChatMessageCommand(sessionId, request.Message, request.MediaType, request.FileName),
                cancellationToken);
            return FromResult(result);
        }
    }

    public record SendLiveChatRequest(string? Message, MediaKind? MediaType, string? FileName);
}

