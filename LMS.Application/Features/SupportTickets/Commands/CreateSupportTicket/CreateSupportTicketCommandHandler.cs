using LMS.API.Services;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.SupportTickets.DTOs;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.SupportTickets.Commands.CreateSupportTicket
{
    public class CreateSupportTicketCommandHandler
        : IRequestHandler<CreateSupportTicketCommand, Result<SupportTicketSummaryDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly ISupportRealtimeNotifier _notifier;

        public CreateSupportTicketCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            ISupportRealtimeNotifier notifier)
        {
            _context = context;
            _currentUserService = currentUserService;
            _notifier = notifier;
        }

        public async Task<Result<SupportTicketSummaryDto>> Handle(
            CreateSupportTicketCommand request,
            CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;
            if (userId == Guid.Empty)
            {
                return Result<SupportTicketSummaryDto>.Failure("User", "Unauthorized", StatusCodes.Status401Unauthorized);
            }

            var user = await _context.ApplicationUsers
                .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

            if (user == null)
            {
                return Result<SupportTicketSummaryDto>.Failure("User", "User not found", StatusCodes.Status404NotFound);
            }

            var category = await _context.SupportCategories
                .FirstOrDefaultAsync(c => c.Id == request.CategoryId, cancellationToken);

            if (category == null)
            {
                return Result<SupportTicketSummaryDto>.Failure("Category", "Selected support category not found", StatusCodes.Status404NotFound);
            }

            // Generate ticket code e.g. TICK-1049
            var totalTicketsCount = await _context.SupportTickets.CountAsync(cancellationToken);
            var ticketNumber = $"TICK-{1000 + totalTicketsCount + 1}";

            var ticket = SupportTicket.Create(
                ticketNumber,
                userId,
                request.CategoryId,
                request.Priority,
                request.Subject.Trim(),
                request.Description.Trim(),
                request.RelatedCourseId,
                request.RelatedLessonId,
                request.RelatedSessionId);

            if (request.Attachments != null && request.Attachments.Count > 0)
            {
                foreach (var att in request.Attachments)
                {
                    var attachmentEntity = SupportTicketAttachment.Create(
                        ticket.Id,
                        att.FileName,
                        att.FileUrl,
                        att.FileSize,
                        att.FileType,
                        null,
                        userId.ToString());
                    ticket.Attachments.Add(attachmentEntity);
                }
            }

            await _context.SupportTickets.AddAsync(ticket, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            var requesterRole = _currentUserService.UserTypes switch
            {
                (int)UserType.Instructor => "Instructor",
                (int)UserType.Learner => "Learner",
                (int)UserType.Admin => "Admin",
                (int)UserType.SubAdmin => "Support Staff",
                _ => "User"
            };

            var dto = SupportTicketMapper.ToSummaryDto(ticket, requesterRole);

            // Notify real-time
            try
            {
                await _notifier.TicketCreatedAsync(ticket.Id, ticket.TicketNumber, cancellationToken);
            }
            catch
            {
                // Realtime notification shouldn't fail the primary flow
            }

            return Result<SupportTicketSummaryDto>.Success(dto, "Ticket created successfully", StatusCodes.Status201Created);
        }
    }
}
