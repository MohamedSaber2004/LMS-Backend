using LMS.Application.Features.SupportTickets.DTOs;
using LMS.Domain.Entities;
using LMS.Domain.Enums;

namespace LMS.Application.Features.SupportTickets
{
    public static class SupportTicketMapper
    {
        public static string GetCategoryDisplayName(SupportTicketCategory category) => category switch
        {
            SupportTicketCategory.CurriculumAndVideo => "Curriculum & Video",
            SupportTicketCategory.BillingAndSubscriptions => "Billing & Subscriptions",
            SupportTicketCategory.StudentAccounts => "Student Accounts",
            SupportTicketCategory.ExamsAndGrading => "Exams & Grading",
            SupportTicketCategory.TechnicalAndPlatform => "Technical & Platform",
            SupportTicketCategory.GeneralInquiry => "General Inquiry",
            _ => category.ToString()
        };

        public static string GetPriorityDisplayName(SupportTicketPriority priority) => priority switch
        {
            SupportTicketPriority.Low => "Low",
            SupportTicketPriority.Medium => "Medium",
            SupportTicketPriority.High => "High",
            SupportTicketPriority.Urgent => "Urgent",
            _ => priority.ToString()
        };

        public static string GetStatusDisplayName(SupportTicketStatus status) => status switch
        {
            SupportTicketStatus.Open => "Open",
            SupportTicketStatus.InProgress => "In Progress",
            SupportTicketStatus.Resolved => "Resolved",
            SupportTicketStatus.Closed => "Closed",
            _ => status.ToString()
        };

        public static SupportTicketSummaryDto ToSummaryDto(SupportTicket ticket, string requesterRole)
        {
            var categoryName = ticket.SupportCategory != null && !string.IsNullOrWhiteSpace(ticket.SupportCategory.Name)
                ? ticket.SupportCategory.Name
                : GetCategoryDisplayName(ticket.Category);

            return new SupportTicketSummaryDto
            {
                Id = ticket.Id,
                TicketNumber = ticket.TicketNumber,
                Subject = ticket.Subject,
                Category = ticket.Category,
                CategoryName = categoryName,
                Priority = ticket.Priority,
                PriorityName = GetPriorityDisplayName(ticket.Priority),
                Status = ticket.Status,
                StatusName = GetStatusDisplayName(ticket.Status),
                RequesterId = ticket.RequesterId,
                RequesterName = ticket.Requester?.FullName ?? string.Empty,
                RequesterEmail = ticket.Requester?.Email,
                RequesterAvatarUrl = ticket.Requester?.ProfilePictureUrl,
                RequesterRole = requesterRole,
                AssignedToUserId = ticket.AssignedToUserId,
                AssignedToName = ticket.AssignedToUser?.FullName,
                AssignedToAvatarUrl = ticket.AssignedToUser?.ProfilePictureUrl,
                SatisfactionRating = ticket.SatisfactionRating,
                CreatedAt = ticket.CreatedAt,
                UpdatedAt = ticket.UpdatedAt,
                MessagesCount = ticket.Messages?.Count ?? 0
            };
        }

        public static SupportTicketAttachmentDto ToAttachmentDto(SupportTicketAttachment attachment)
        {
            return new SupportTicketAttachmentDto
            {
                Id = attachment.Id,
                TicketId = attachment.TicketId,
                MessageId = attachment.MessageId,
                FileName = attachment.FileName,
                FileUrl = attachment.FileUrl,
                FileSize = attachment.FileSize,
                FileType = attachment.FileType
            };
        }

        public static SupportTicketMessageDto ToMessageDto(SupportTicketMessage message, string senderRole)
        {
            return new SupportTicketMessageDto
            {
                Id = message.Id,
                TicketId = message.TicketId,
                SenderId = message.SenderId,
                SenderName = message.Sender?.FullName ?? string.Empty,
                SenderAvatarUrl = message.Sender?.ProfilePictureUrl,
                SenderRole = senderRole,
                Content = message.Content,
                IsInternalNote = message.IsInternalNote,
                CreatedAt = message.CreatedAt,
                Attachments = message.Attachments?.Select(ToAttachmentDto).ToList() ?? new List<SupportTicketAttachmentDto>()
            };
        }
    }
}
