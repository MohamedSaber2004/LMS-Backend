using LMS.API.Services;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.SupportTickets.DTOs;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.SupportTickets.Queries.GetSupportTicketById
{
    public class GetSupportTicketByIdQueryHandler
        : IRequestHandler<GetSupportTicketByIdQuery, Result<SupportTicketDetailDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public GetSupportTicketByIdQueryHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<Result<SupportTicketDetailDto>> Handle(
            GetSupportTicketByIdQuery request,
            CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;
            var isSupportStaff = _currentUserService.UserTypes == (int)UserType.Admin ||
                                 _currentUserService.UserTypes == (int)UserType.SubAdmin;

            var ticket = await _context.SupportTickets
                .AsNoTracking()
                .Include(t => t.Requester)
                .Include(t => t.AssignedToUser)
                .Include(t => t.SupportCategory)
                .Include(t => t.Attachments)
                .Include(t => t.Messages)
                    .ThenInclude(m => m.Sender)
                .Include(t => t.Messages)
                    .ThenInclude(m => m.Attachments)
                .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

            if (ticket == null)
            {
                return Result<SupportTicketDetailDto>.Failure("Ticket", "Ticket not found", StatusCodes.Status404NotFound);
            }

            if (ticket.RequesterId != userId && !isSupportStaff)
            {
                return Result<SupportTicketDetailDto>.Failure("Ticket", "Forbidden", StatusCodes.Status403Forbidden);
            }

            var requesterRole = isSupportStaff ? "Support Staff" : (_currentUserService.UserTypes == (int)UserType.Instructor ? "Instructor" : "Learner");

            // Filter internal notes if the requester is viewing
            var messagesQuery = ticket.Messages.AsEnumerable();
            if (!isSupportStaff)
            {
                messagesQuery = messagesQuery.Where(m => !m.IsInternalNote);
            }

            var messages = messagesQuery
                .OrderBy(m => m.CreatedAt)
                .Select(m =>
                {
                    var senderRole = m.SenderId == ticket.RequesterId ? requesterRole : "Support Staff";
                    return SupportTicketMapper.ToMessageDto(m, senderRole);
                })
                .ToList();

            var attachments = ticket.Attachments
                .Where(a => a.MessageId == null)
                .Select(SupportTicketMapper.ToAttachmentDto)
                .ToList();

            string? courseTitle = null;
            if (ticket.RelatedCourseId.HasValue)
            {
                courseTitle = await _context.Courses
                    .Where(c => c.Id == ticket.RelatedCourseId.Value)
                    .Select(c => c.Title)
                    .FirstOrDefaultAsync(cancellationToken);
            }

            string? lessonTitle = null;
            if (ticket.RelatedLessonId.HasValue)
            {
                lessonTitle = await _context.Lessons
                    .Where(l => l.Id == ticket.RelatedLessonId.Value)
                    .Select(l => l.Title)
                    .FirstOrDefaultAsync(cancellationToken);
            }

            var dto = new SupportTicketDetailDto
            {
                Id = ticket.Id,
                TicketNumber = ticket.TicketNumber,
                Subject = ticket.Subject,
                Description = ticket.Description,
                CategoryId = ticket.SupportCategoryId,
                CategoryName = ticket.SupportCategory != null ? ticket.SupportCategory.Name : "General",
                Priority = ticket.Priority,
                PriorityName = SupportTicketMapper.GetPriorityDisplayName(ticket.Priority),
                Status = ticket.Status,
                StatusName = SupportTicketMapper.GetStatusDisplayName(ticket.Status),
                RequesterId = ticket.RequesterId,
                RequesterName = ticket.Requester?.FullName ?? string.Empty,
                RequesterEmail = ticket.Requester?.Email,
                RequesterAvatarUrl = ticket.Requester?.ProfilePictureUrl,
                RequesterRole = requesterRole,
                AssignedToUserId = ticket.AssignedToUserId,
                AssignedToName = ticket.AssignedToUser?.FullName,
                AssignedToAvatarUrl = ticket.AssignedToUser?.ProfilePictureUrl,
                RelatedCourseId = ticket.RelatedCourseId,
                RelatedCourseTitle = courseTitle,
                RelatedLessonId = ticket.RelatedLessonId,
                RelatedLessonTitle = lessonTitle,
                RelatedSessionId = ticket.RelatedSessionId,
                SatisfactionRating = ticket.SatisfactionRating,
                SatisfactionFeedback = ticket.SatisfactionFeedback,
                FirstResponseAt = ticket.FirstResponseAt,
                ResolvedAt = ticket.ResolvedAt,
                ClosedAt = ticket.ClosedAt,
                CreatedAt = ticket.CreatedAt,
                UpdatedAt = ticket.UpdatedAt,
                Messages = messages,
                Attachments = attachments
            };

            return Result<SupportTicketDetailDto>.Success(dto);
        }
    }
}
