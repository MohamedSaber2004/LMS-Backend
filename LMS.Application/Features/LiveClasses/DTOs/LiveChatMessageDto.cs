using System;
using LMS.Domain.Enums;

namespace LMS.Application.Features.LiveClasses.DTOs
{
    public class LiveChatMessageDto
    {
        public Guid Id { get; set; }
        public Guid SenderId { get; set; }
        public string SenderName { get; set; } = string.Empty;
        public string? Message { get; set; }
        public MediaKind? MediaType { get; set; }
        public string? FileName { get; set; }
        public DateTime SentAtUtc { get; set; }
    }
}
