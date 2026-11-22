using LMS.Application.Common.Models;
using LMS.Application.Features.Conversations.DTOs;
using MediatR;

namespace LMS.Application.Features.Conversations.Commands.StartConversation
{
    public class StartConversationCommand : IRequest<Result<ConversationDto>>
    {
        public Guid CounterpartUserId { get; set; }
    }
}
