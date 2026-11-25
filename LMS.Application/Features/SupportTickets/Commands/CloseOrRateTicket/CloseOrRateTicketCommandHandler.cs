using LMS.API.Services;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.SupportTickets.Commands.CloseOrRateTicket
{
    public class CloseOrRateTicketCommandHandler
        : IRequestHandler<CloseOrRateTicketCommand, Result<bool>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly ISupportRealtimeNotifier _notifier;

        public CloseOrRateTicketCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            ISupportRealtimeNotifier notifier)
        {
            _context = context;
            _currentUserService = currentUserService;
            _notifier = notifier;
        }

        public async Task<Result<bool>> Handle(
            CloseOrRateTicketCommand request,
            CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;
            var ticket = await _context.SupportTickets
                .FirstOrDefaultAsync(t => t.Id == request.TicketId, cancellationToken);

            if (ticket == null)
            {
                return Result<bool>.Failure("Ticket", "Ticket not found", StatusCodes.Status404NotFound);
            }

            var isSupportStaff = _currentUserService.UserTypes == (int)UserType.Admin ||
                                 _currentUserService.UserTypes == (int)UserType.SubAdmin;

            if (ticket.RequesterId != userId && !isSupportStaff)
            {
                return Result<bool>.Failure("Ticket", "Forbidden", StatusCodes.Status403Forbidden);
            }

            if (request.Rating.HasValue)
            {
                ticket.SubmitSatisfaction(request.Rating.Value, request.Feedback, userId.ToString());
            }

            if (request.CloseTicket)
            {
                ticket.UpdateStatus(SupportTicketStatus.Closed, userId.ToString());
                try
                {
                    await _notifier.TicketStatusChangedAsync(ticket.Id, SupportTicketStatus.Closed, cancellationToken);
                }
                catch
                {
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
            return Result<bool>.Success(true, "Ticket updated successfully", StatusCodes.Status200OK);
        }
    }
}
