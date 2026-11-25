using LMS.Application.Common.Models;
using MediatR;

namespace LMS.Application.Features.SupportTickets.Commands.Admin.AdminAssignTicket
{
    public class AdminAssignTicketCommand : IRequest<Result<bool>>
    {
        public Guid TicketId { get; set; }
        public Guid? AssignedToUserId { get; set; }
    }
}
