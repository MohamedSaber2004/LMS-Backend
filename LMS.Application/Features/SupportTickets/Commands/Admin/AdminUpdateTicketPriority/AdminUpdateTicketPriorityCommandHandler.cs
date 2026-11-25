using LMS.API.Services;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.SupportTickets.Commands.Admin.AdminUpdateTicketPriority
{
    public class AdminUpdateTicketPriorityCommandHandler
        : IRequestHandler<AdminUpdateTicketPriorityCommand, Result<bool>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public AdminUpdateTicketPriorityCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<Result<bool>> Handle(
            AdminUpdateTicketPriorityCommand request,
            CancellationToken cancellationToken)
        {
            var ticket = await _context.SupportTickets
                .FirstOrDefaultAsync(t => t.Id == request.TicketId, cancellationToken);

            if (ticket == null)
            {
                return Result<bool>.Failure("Ticket", "Ticket not found", StatusCodes.Status404NotFound);
            }

            ticket.UpdatePriority(request.Priority, _currentUserService.UserId.ToString());
            await _context.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true, "Ticket priority updated successfully");
        }
    }
}
