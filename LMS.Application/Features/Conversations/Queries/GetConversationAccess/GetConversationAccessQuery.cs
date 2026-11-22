using LMS.Application.Common.Models;
using LMS.Application.Features.Conversations.DTOs;
using MediatR;

namespace LMS.Application.Features.Conversations.Queries.GetConversationAccess
{
    public class GetConversationAccessQuery : IRequest<Result<ConversationAccessDto>>
    {
        public Guid ConversationId { get; set; }
    }
}
