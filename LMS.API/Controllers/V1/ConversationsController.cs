using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.Conversations.Commands.MarkRead;
using LMS.Application.Features.Conversations.Commands.SendMessage;
using LMS.Application.Features.Conversations.Commands.StartConversation;
using LMS.Application.Features.Conversations.DTOs;
using LMS.Application.Features.Conversations.Queries.GetConversationById;
using LMS.Application.Features.Conversations.Queries.GetConversationMessages;
using LMS.Application.Features.Conversations.Queries.GetMyConversations;
using LMS.Application.Features.Conversations.Queries.GetUnreadCount;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Learner · Instructor (approved)]
    /// One-to-one chat between a learner and an instructor. Realtime events are delivered
    /// through the /hubs/conversations SignalR hub; these endpoints are the REST fallback.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Conversations.Base)]
    [Tags("Conversations")]
    [Authorize]
    [RoleAuthorize(UserType.Learner, UserType.Instructor)]
    public class ConversationsController : BaseController
    {
        /// <summary>
        /// Start a direct conversation with a learner or an instructor. Returns the existing
        /// conversation when one already exists for the pair.
        /// </summary>
        [HttpPost(ApiRoutes.Conversations.GetAll)]
        [ProducesResponseType(typeof(ApiResponse<ConversationDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<ConversationDto>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<ConversationDto>), StatusCodes.Status403Forbidden)]
        public async Task<ActionResult> Start(
            [FromBody] StartConversationCommand command,
            CancellationToken cancellationToken)
        {
            return FromResult(await Mediator.Send(command, cancellationToken));
        }

        /// <summary>
        /// List the caller's conversations, newest activity first.
        /// </summary>
        [HttpGet(ApiRoutes.Conversations.GetAll)]
        [ProducesResponseType(typeof(ApiResponse<PagginatedResult<ConversationDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult> GetMine(
            [FromQuery] GetMyConversationsQuery query,
            CancellationToken cancellationToken)
        {
            return FromResult(await Mediator.Send(query, cancellationToken));
        }

        /// <summary>
        /// Get one conversation with its participants, last message and the caller's unread count.
        /// </summary>
        [HttpGet(ApiRoutes.Conversations.GetById)]
        [ProducesResponseType(typeof(ApiResponse<ConversationDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<ConversationDto>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetById(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var query = new GetConversationByIdQuery { ConversationId = id };
            return FromResult(await Mediator.Send(query, cancellationToken));
        }

        /// <summary>
        /// Get a page of messages ordered oldest to newest. Page backward with beforeSeq.
        /// </summary>
        [HttpGet(ApiRoutes.Conversations.Messages)]
        [ProducesResponseType(typeof(ApiResponse<ConversationMessagePageDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<ConversationMessagePageDto>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetMessages(
            [FromRoute] Guid id,
            [FromQuery] long? beforeSeq,
            [FromQuery] int pageSize,
            CancellationToken cancellationToken)
        {
            var query = new GetConversationMessagesQuery
            {
                ConversationId = id,
                BeforeSeq = beforeSeq,
                PageSize = pageSize
            };

            return FromResult(await Mediator.Send(query, cancellationToken));
        }

        /// <summary>
        /// Send a text or attachment message to a conversation.
        /// </summary>
        [HttpPost(ApiRoutes.Conversations.Messages)]
        [ProducesResponseType(typeof(ApiResponse<ConversationMessageDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<ConversationMessageDto>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<ConversationMessageDto>), StatusCodes.Status403Forbidden)]
        public async Task<ActionResult> SendMessage(
            [FromRoute] Guid id,
            [FromBody] SendMessageCommand command,
            CancellationToken cancellationToken)
        {
            command.ConversationId = id;
            return FromResult(await Mediator.Send(command, cancellationToken));
        }

        /// <summary>
        /// Mark the conversation as read up to the supplied message sequence.
        /// </summary>
        [HttpPost(ApiRoutes.Conversations.Read)]
        [ProducesResponseType(typeof(ApiResponse<ReadChangedDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<ReadChangedDto>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<ReadChangedDto>), StatusCodes.Status403Forbidden)]
        public async Task<ActionResult> MarkRead(
            [FromRoute] Guid id,
            [FromBody] MarkReadCommand command,
            CancellationToken cancellationToken)
        {
            command.ConversationId = id;
            return FromResult(await Mediator.Send(command, cancellationToken));
        }

        /// <summary>
        /// Total unread messages across all of the caller's conversations.
        /// </summary>
        [HttpGet(ApiRoutes.Conversations.UnreadCount)]
        [ProducesResponseType(typeof(ApiResponse<UnreadCountDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult> GetUnreadCount(CancellationToken cancellationToken)
        {
            return FromResult(await Mediator.Send(new GetUnreadCountQuery(), cancellationToken));
        }
    }
}
