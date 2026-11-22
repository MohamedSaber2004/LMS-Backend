using LMS.Domain.Enums;

namespace LMS.Application.Features.Conversations.DTOs
{
    public class ConversationParticipantDto
    {
        public Guid UserId { get; set; }
        public Guid? InstructorId { get; set; }
        public Guid? LearnerId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? ProfilePictureUrl { get; set; }
        public bool IsInstructor { get; set; }
        public bool IsOnline { get; set; }
    }

    public class ConversationMessageDto
    {
        public Guid Id { get; set; }
        public Guid ConversationId { get; set; }
        public long Seq { get; set; }
        public Guid SenderUserId { get; set; }
        public string? Body { get; set; }
        public MediaKind? MediaKind { get; set; }
        public string? AttachmentUrl { get; set; }
        public string? AttachmentName { get; set; }
        public string SentAt { get; set; } = string.Empty;
    }

    public class ConversationDto
    {
        public Guid Id { get; set; }
        public ConversationType Type { get; set; }
        public IReadOnlyCollection<ConversationParticipantDto> Participants { get; set; } = Array.Empty<ConversationParticipantDto>();
        public ConversationMessageDto? LastMessage { get; set; }
        public int UnreadCount { get; set; }
        public string CreatedAt { get; set; } = string.Empty;
        public string LastActivityAt { get; set; } = string.Empty;
    }

    public class ConversationMessagePageDto
    {
        public IReadOnlyCollection<ConversationMessageDto> Items { get; set; } = Array.Empty<ConversationMessageDto>();
        public bool HasMore { get; set; }
        public long? NextBeforeSeq { get; set; }
    }

    public class ConversationAccessDto
    {
        public Guid ConversationId { get; set; }
        public long LatestSeq { get; set; }
    }

    public class UnreadCountDto
    {
        public int UnreadCount { get; set; }
    }

    public class UnreadChangedDto
    {
        public Guid ConversationId { get; set; }
        public int UnreadCount { get; set; }
    }

    public class ReadChangedDto
    {
        public Guid ConversationId { get; set; }
        public Guid UserId { get; set; }
        public long LastReadSeq { get; set; }
    }
}
