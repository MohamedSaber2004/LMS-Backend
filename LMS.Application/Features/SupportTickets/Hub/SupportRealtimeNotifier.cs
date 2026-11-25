using LMS.Application.Common.Interfaces;
using LMS.Application.Features.SupportTickets.DTOs;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.SignalR;

namespace LMS.Application.Features.SupportTickets.Hub
{
    public class SupportRealtimeNotifier : ISupportRealtimeNotifier
    {
        private readonly IHubContext<SupportTicketHub> _hubContext;

        public SupportRealtimeNotifier(IHubContext<SupportTicketHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task TicketCreatedAsync(Guid ticketId, string ticketNumber, CancellationToken cancellationToken = default)
        {
            await _hubContext.Clients.Group("support_staff")
                .SendAsync("TicketCreated", new { ticketId, ticketNumber }, cancellationToken);
        }

        public async Task TicketStatusChangedAsync(Guid ticketId, SupportTicketStatus status, CancellationToken cancellationToken = default)
        {
            await _hubContext.Clients.Group($"ticket_{ticketId}")
                .SendAsync("TicketStatusChanged", new { ticketId, status = (int)status, statusName = status.ToString() }, cancellationToken);

            await _hubContext.Clients.Group("support_staff")
                .SendAsync("TicketStatusChanged", new { ticketId, status = (int)status, statusName = status.ToString() }, cancellationToken);
        }

        public async Task TicketAssignedAsync(Guid ticketId, Guid? assignedToUserId, CancellationToken cancellationToken = default)
        {
            await _hubContext.Clients.Group($"ticket_{ticketId}")
                .SendAsync("TicketAssigned", new { ticketId, assignedToUserId }, cancellationToken);

            await _hubContext.Clients.Group("support_staff")
                .SendAsync("TicketAssigned", new { ticketId, assignedToUserId }, cancellationToken);
        }

        public async Task TicketMessageReceivedAsync(Guid ticketId, SupportTicketMessageDto message, CancellationToken cancellationToken = default)
        {
            if (message.IsInternalNote)
            {
                // Only send internal notes to support staff
                await _hubContext.Clients.Group("support_staff")
                    .SendAsync("TicketMessageReceived", message, cancellationToken);
            }
            else
            {
                await _hubContext.Clients.Group($"ticket_{ticketId}")
                    .SendAsync("TicketMessageReceived", message, cancellationToken);

                await _hubContext.Clients.Group("support_staff")
                    .SendAsync("TicketMessageReceived", message, cancellationToken);
            }
        }
    }
}
