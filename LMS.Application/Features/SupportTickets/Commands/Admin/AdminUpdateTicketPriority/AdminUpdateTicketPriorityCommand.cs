using LMS.Application.Common.Models;
using LMS.Domain.Enums;
using MediatR;

namespace LMS.Application.Features.SupportTickets.Commands.Admin.AdminUpdateTicketPriority
{
    public class AdminUpdateTicketPriorityCommand : IRequest<Result<bool>>
    {
        public Guid TicketId { get; set; }
        public SupportTicketPriority Priority { get; set; }
    }
}
