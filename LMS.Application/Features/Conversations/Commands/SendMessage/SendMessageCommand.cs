using LMS.Application.Common.Models;
using LMS.Application.Features.Conversations.DTOs;
using LMS.Domain.Enums;
using MediatR;

namespace LMS.Application.Features.Conversations.Commands.SendMessage
{
    public class SendMessageCommand : IRequest<Result<ConversationMessageDto>>
    {
        public Guid ConversationId { get; set; }
        public string? Body { get; set; }
        public MediaKind? MediaKind { get; set; }
        public string? AttachmentUrl { get; set; }
        public string? AttachmentName { get; set; }
    }
}
