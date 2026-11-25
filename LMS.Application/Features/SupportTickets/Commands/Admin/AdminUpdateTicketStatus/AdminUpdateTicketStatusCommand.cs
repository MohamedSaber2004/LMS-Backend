using LMS.Application.Common.Models;
using LMS.Domain.Enums;
using MediatR;

namespace LMS.Application.Features.SupportTickets.Commands.Admin.AdminUpdateTicketStatus
{
    public class AdminUpdateTicketStatusCommand : IRequest<Result<bool>>
    {
        public Guid TicketId { get; set; }
        public SupportTicketStatus Status { get; set; }
    }
}
