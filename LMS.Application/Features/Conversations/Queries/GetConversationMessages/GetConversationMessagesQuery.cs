using LMS.Application.Common.Models;
using LMS.Application.Features.Conversations.DTOs;
using MediatR;

namespace LMS.Application.Features.Conversations.Queries.GetConversationMessages
{
    public class GetConversationMessagesQuery : IRequest<Result<ConversationMessagePageDto>>
    {
        public Guid ConversationId { get; set; }
        public long? BeforeSeq { get; set; }
        public int PageSize { get; set; } = 30;
    }
}
