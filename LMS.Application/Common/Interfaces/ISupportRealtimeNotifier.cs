using LMS.Application.Features.SupportTickets.DTOs;
using LMS.Domain.Enums;

namespace LMS.Application.Common.Interfaces
{
    public interface ISupportRealtimeNotifier
    {
        Task TicketCreatedAsync(Guid ticketId, string ticketNumber, CancellationToken cancellationToken = default);
        Task TicketStatusChangedAsync(Guid ticketId, SupportTicketStatus status, CancellationToken cancellationToken = default);
        Task TicketAssignedAsync(Guid ticketId, Guid? assignedToUserId, CancellationToken cancellationToken = default);
        Task TicketMessageReceivedAsync(Guid ticketId, SupportTicketMessageDto message, CancellationToken cancellationToken = default);
    }
}
