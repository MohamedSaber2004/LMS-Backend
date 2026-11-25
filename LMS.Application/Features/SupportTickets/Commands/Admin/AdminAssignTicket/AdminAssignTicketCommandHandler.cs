using LMS.API.Services;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.SupportTickets.Commands.Admin.AdminAssignTicket
{
    public class AdminAssignTicketCommandHandler
        : IRequestHandler<AdminAssignTicketCommand, Result<bool>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly ISupportRealtimeNotifier _notifier;

        public AdminAssignTicketCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            ISupportRealtimeNotifier notifier)
        {
            _context = context;
            _currentUserService = currentUserService;
            _notifier = notifier;
        }

        public async Task<Result<bool>> Handle(
            AdminAssignTicketCommand request,
            CancellationToken cancellationToken)
        {
            var ticket = await _context.SupportTickets
                .FirstOrDefaultAsync(t => t.Id == request.TicketId, cancellationToken);

            if (ticket == null)
            {
                return Result<bool>.Failure("Ticket", "Ticket not found", StatusCodes.Status404NotFound);
            }

            if (request.AssignedToUserId.HasValue)
            {
                var userExists = await _context.ApplicationUsers
                    .AnyAsync(u => u.Id == request.AssignedToUserId.Value, cancellationToken);

                if (!userExists)
                {
                    return Result<bool>.Failure("AssignedToUserId", "Assigned staff user not found", StatusCodes.Status400BadRequest);
                }
            }

            ticket.AssignTo(request.AssignedToUserId, _currentUserService.UserId.ToString());
            await _context.SaveChangesAsync(cancellationToken);

            try
            {
                await _notifier.TicketAssignedAsync(ticket.Id, request.AssignedToUserId, cancellationToken);
            }
            catch
            {
            }

            return Result<bool>.Success(true, "Ticket assigned successfully");
        }
    }
}
