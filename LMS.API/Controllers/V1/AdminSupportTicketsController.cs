using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.SupportTickets.Commands.AddTicketMessage;
using LMS.Application.Features.SupportTickets.Commands.Admin.AdminAssignTicket;
using LMS.Application.Features.SupportTickets.Commands.Admin.AdminUpdateTicketPriority;
using LMS.Application.Features.SupportTickets.Commands.Admin.AdminUpdateTicketStatus;
using LMS.Application.Features.SupportTickets.DTOs;
using LMS.Application.Features.SupportTickets.Queries.Admin.GetAllSupportTicketsPaginated;
using LMS.Application.Features.SupportTickets.Queries.Admin.GetSupportTicketsKpi;
using LMS.Application.Features.SupportTickets.Queries.GetSupportTicketById;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Admin Â· SubAdmin (per granted permission code)]
    /// Central support ticket desk management matching the Sophia LMS Support Dashboard.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.SupportTickets.AdminBase)]
    [Tags("Admin: Support Tickets")]
    [RoleAuthorize(UserType.Admin, UserType.SubAdmin)]
    public class AdminSupportTicketsController : BaseController
    {
        /// <summary>
        /// Get all tickets across learners and instructors with filters for status, priority, category, requester role, and search.
        /// </summary>
        [HttpGet(ApiRoutes.SupportTickets.GetAll)]
        [RequirePermission(AdminPermission.SupportTicketsRead)]
        [ProducesResponseType(typeof(ApiResponse<PagginatedResult<SupportTicketSummaryDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllTickets([FromQuery] GetAllSupportTicketsPaginatedQuery query, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(query, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Get support dashboard KPI metric cards (lifetime tickets, in progress, resolution time, CSAT satisfaction).
        /// </summary>
        [HttpGet(ApiRoutes.SupportTickets.Kpi)]
        [RequirePermission(AdminPermission.SupportTicketsRead)]
        [ProducesResponseType(typeof(ApiResponse<SupportTicketKpiDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetKpiMetrics(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetSupportTicketsKpiQuery(), cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Get full ticket detail, conversation thread (including staff internal notes), and attachments.
        /// </summary>
        [HttpGet(ApiRoutes.SupportTickets.GetById)]
        [RequirePermission(AdminPermission.SupportTicketsRead)]
        [ProducesResponseType(typeof(ApiResponse<SupportTicketDetailDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTicketById([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetSupportTicketByIdQuery(id), cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Reply to a support ticket or add an internal staff note.
        /// </summary>
        [HttpPost(ApiRoutes.SupportTickets.Messages)]
        [RequirePermission(AdminPermission.SupportTicketsUpdate)]
        [ProducesResponseType(typeof(ApiResponse<SupportTicketMessageDto>), StatusCodes.Status201Created)]
        public async Task<IActionResult> AddMessage([FromRoute] Guid id, [FromBody] AddTicketMessageCommand command, CancellationToken cancellationToken)
        {
            command.TicketId = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Assign a ticket to a support staff agent or unassign it.
        /// </summary>
        [HttpPut(ApiRoutes.SupportTickets.Assign)]
        [RequirePermission(AdminPermission.SupportTicketsAssign)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> AssignTicket([FromRoute] Guid id, [FromBody] AdminAssignTicketCommand command, CancellationToken cancellationToken)
        {
            command.TicketId = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Update ticket status (Open, InProgress, Resolved, Closed).
        /// </summary>
        [HttpPut(ApiRoutes.SupportTickets.Status)]
        [RequirePermission(AdminPermission.SupportTicketsUpdate)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateStatus([FromRoute] Guid id, [FromBody] AdminUpdateTicketStatusCommand command, CancellationToken cancellationToken)
        {
            command.TicketId = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Update ticket priority (Low, Medium, High, Urgent).
        /// </summary>
        [HttpPut(ApiRoutes.SupportTickets.Priority)]
        [RequirePermission(AdminPermission.SupportTicketsUpdate)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdatePriority([FromRoute] Guid id, [FromBody] AdminUpdateTicketPriorityCommand command, CancellationToken cancellationToken)
        {
            command.TicketId = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }
    }
}
