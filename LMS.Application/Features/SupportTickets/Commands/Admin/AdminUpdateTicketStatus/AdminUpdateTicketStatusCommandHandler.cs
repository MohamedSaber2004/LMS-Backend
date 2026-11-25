using LMS.API.Services;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.SupportTickets.Commands.Admin.AdminUpdateTicketStatus
{
    public class AdminUpdateTicketStatusCommandHandler
        : IRequestHandler<AdminUpdateTicketStatusCommand, Result<bool>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly ISupportRealtimeNotifier _notifier;

        public AdminUpdateTicketStatusCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            ISupportRealtimeNotifier notifier)
        {
            _context = context;
            _currentUserService = currentUserService;
            _notifier = notifier;
        }

        public async Task<Result<bool>> Handle(
            AdminUpdateTicketStatusCommand request,
            CancellationToken cancellationToken)
        {
            var ticket = await _context.SupportTickets
                .FirstOrDefaultAsync(t => t.Id == request.TicketId, cancellationToken);

            if (ticket == null)
            {
                return Result<bool>.Failure("Ticket", "Ticket not found", StatusCodes.Status404NotFound);
            }

            ticket.UpdateStatus(request.Status, _currentUserService.UserId.ToString());
            await _context.SaveChangesAsync(cancellationToken);

            try
            {
                await _notifier.TicketStatusChangedAsync(ticket.Id, request.Status, cancellationToken);
            }
            catch
            {
            }

            return Result<bool>.Success(true, "Ticket status updated successfully");
        }
    }
}
