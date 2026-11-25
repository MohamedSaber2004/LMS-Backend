using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.SupportTickets.Commands.AddTicketMessage;
using LMS.Application.Features.SupportTickets.Commands.CloseOrRateTicket;
using LMS.Application.Features.SupportTickets.Commands.CreateSupportTicket;
using LMS.Application.Features.SupportTickets.DTOs;
using LMS.Application.Features.SupportTickets.Queries.GetMySupportTickets;
using LMS.Application.Features.SupportTickets.Queries.GetSupportTicketById;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Learner]
    /// Student portal for creating and tracking support tickets and replying to support staff.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.SupportTickets.LearnerBase)]
    [Tags("Learner: Support Tickets")]
    [RoleAuthorize(UserType.Learner)]
    public class LearnerSupportTicketsController : BaseController
    {
        /// <summary>
        /// Get all tickets submitted by the current learner (paginated, with optional filters).
        /// </summary>
        [HttpGet(ApiRoutes.SupportTickets.GetMy)]
        [ProducesResponseType(typeof(ApiResponse<PagginatedResult<SupportTicketSummaryDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMyTickets([FromQuery] GetMySupportTicketsQuery query, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(query, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Create a new support ticket.
        /// </summary>
        [HttpPost(ApiRoutes.SupportTickets.Create)]
        [ProducesResponseType(typeof(ApiResponse<SupportTicketSummaryDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateTicket([FromBody] CreateSupportTicketCommand command, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Get support ticket details, conversation thread, and attachments.
        /// </summary>
        [HttpGet(ApiRoutes.SupportTickets.GetById)]
        [ProducesResponseType(typeof(ApiResponse<SupportTicketDetailDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTicketById([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetSupportTicketByIdQuery(id), cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Reply to a support ticket thread.
        /// </summary>
        [HttpPost(ApiRoutes.SupportTickets.Messages)]
        [ProducesResponseType(typeof(ApiResponse<SupportTicketMessageDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddMessage([FromRoute] Guid id, [FromBody] AddTicketMessageCommand command, CancellationToken cancellationToken)
        {
            command.TicketId = id;
            command.IsInternalNote = false;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Close ticket or submit satisfaction rating (1-5 stars) and feedback.
        /// </summary>
        [HttpPost(ApiRoutes.SupportTickets.Rate)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> CloseOrRateTicket([FromRoute] Guid id, [FromBody] CloseOrRateTicketCommand command, CancellationToken cancellationToken)
        {
            command.TicketId = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }
    }
}
