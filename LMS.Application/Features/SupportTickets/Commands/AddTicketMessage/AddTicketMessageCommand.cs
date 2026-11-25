using LMS.Application.Common.Models;
using LMS.Application.Features.SupportTickets.Commands.CreateSupportTicket;
using LMS.Application.Features.SupportTickets.DTOs;
using MediatR;

namespace LMS.Application.Features.SupportTickets.Commands.AddTicketMessage
{
    public class AddTicketMessageCommand : IRequest<Result<SupportTicketMessageDto>>
    {
        public Guid TicketId { get; set; }
        public string Content { get; set; } = string.Empty;
        public bool IsInternalNote { get; set; }
        public List<CreateSupportTicketAttachmentInput> Attachments { get; set; } = new();
    }
}
