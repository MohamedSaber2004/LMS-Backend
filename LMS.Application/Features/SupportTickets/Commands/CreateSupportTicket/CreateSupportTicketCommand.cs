using LMS.Application.Common.Models;
using LMS.Application.Features.SupportTickets.DTOs;
using LMS.Domain.Enums;
using MediatR;

namespace LMS.Application.Features.SupportTickets.Commands.CreateSupportTicket
{
    public class CreateSupportTicketAttachmentInput
    {
        public string FileName { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string FileType { get; set; } = string.Empty;
    }

    public class CreateSupportTicketCommand : IRequest<Result<SupportTicketSummaryDto>>
    {
        public string Subject { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public SupportTicketCategory Category { get; set; }
        public Guid? SupportCategoryId { get; set; }
        public SupportTicketPriority Priority { get; set; } = SupportTicketPriority.Medium;
        public Guid? RelatedCourseId { get; set; }
        public Guid? RelatedLessonId { get; set; }
        public Guid? RelatedSessionId { get; set; }
        public List<CreateSupportTicketAttachmentInput> Attachments { get; set; } = new();
    }
}
