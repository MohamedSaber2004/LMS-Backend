using LMS.Application.Common.Models;
using MediatR;

namespace LMS.Application.Features.SupportTickets.Commands.CloseOrRateTicket
{
    public class CloseOrRateTicketCommand : IRequest<Result<bool>>
    {
        public Guid TicketId { get; set; }
        public int? Rating { get; set; }
        public string? Feedback { get; set; }
        public bool CloseTicket { get; set; } = true;
    }
}
