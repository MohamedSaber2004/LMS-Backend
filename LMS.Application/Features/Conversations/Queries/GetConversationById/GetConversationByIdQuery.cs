using LMS.Application.Common.Models;
using LMS.Application.Features.Conversations.DTOs;
using MediatR;

namespace LMS.Application.Features.Conversations.Queries.GetConversationById
{
    public class GetConversationByIdQuery : IRequest<Result<ConversationDto>>
    {
        public Guid ConversationId { get; set; }
    }
}
