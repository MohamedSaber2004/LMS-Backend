using LMS.API.Services;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.SupportTickets.DTOs;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.SupportTickets.Commands.AddTicketMessage
{
    public class AddTicketMessageCommandHandler
        : IRequestHandler<AddTicketMessageCommand, Result<SupportTicketMessageDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly ISupportRealtimeNotifier _notifier;

        public AddTicketMessageCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            ISupportRealtimeNotifier notifier)
        {
            _context = context;
            _currentUserService = currentUserService;
            _notifier = notifier;
        }

        public async Task<Result<SupportTicketMessageDto>> Handle(
            AddTicketMessageCommand request,
            CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;
            if (userId == Guid.Empty)
            {
                return Result<SupportTicketMessageDto>.Failure("User", "Unauthorized", StatusCodes.Status401Unauthorized);
            }

            var ticket = await _context.SupportTickets
                .Include(t => t.Requester)
                .FirstOrDefaultAsync(t => t.Id == request.TicketId, cancellationToken);

            if (ticket == null)
            {
                return Result<SupportTicketMessageDto>.Failure("Ticket", "Ticket not found", StatusCodes.Status404NotFound);
            }

            var isSupportStaff = _currentUserService.UserTypes == (int)UserType.Admin ||
                                 _currentUserService.UserTypes == (int)UserType.SubAdmin;

            // Only ticket owner or support staff can add messages
            if (ticket.RequesterId != userId && !isSupportStaff)
            {
                return Result<SupportTicketMessageDto>.Failure("Ticket", "Forbidden to reply to this ticket", StatusCodes.Status403Forbidden);
            }

            // Only support staff can add internal notes
            var isInternalNote = request.IsInternalNote && isSupportStaff;

            var message = SupportTicketMessage.Create(
                ticket.Id,
                userId,
                request.Content.Trim(),
                isInternalNote);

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
                        message.Id,
                        userId.ToString());
                    message.Attachments.Add(attachmentEntity);
                }
            }

            // Status transitions & SLA
            if (isSupportStaff)
            {
                ticket.RecordFirstResponse(DateTime.UtcNow, userId.ToString());
            }
            else
            {
                // If requester replies to resolved/closed ticket, move back to Open
                if (ticket.Status == SupportTicketStatus.Resolved)
                {
                    ticket.UpdateStatus(SupportTicketStatus.Open, userId.ToString());
                }
            }

            await _context.SupportTicketMessages.AddAsync(message, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            var sender = await _context.ApplicationUsers.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
            var senderRole = isSupportStaff ? "Support Staff" : (_currentUserService.UserTypes == (int)UserType.Instructor ? "Instructor" : "Learner");

            var dto = new SupportTicketMessageDto
            {
                Id = message.Id,
                TicketId = ticket.Id,
                SenderId = userId,
                SenderName = sender?.FullName ?? string.Empty,
                SenderAvatarUrl = sender?.ProfilePictureUrl,
                SenderRole = senderRole,
                Content = message.Content,
                IsInternalNote = message.IsInternalNote,
                CreatedAt = message.CreatedAt,
                Attachments = message.Attachments.Select(SupportTicketMapper.ToAttachmentDto).ToList()
            };

            // Notify via SignalR
            try
            {
                await _notifier.TicketMessageReceivedAsync(ticket.Id, dto, cancellationToken);
            }
            catch
            {
            }

            return Result<SupportTicketMessageDto>.Success(dto, "Message sent successfully", StatusCodes.Status201Created);
        }
    }
}
