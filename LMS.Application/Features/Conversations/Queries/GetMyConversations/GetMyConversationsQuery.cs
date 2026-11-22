using LMS.Application.Common.Models;
using LMS.Application.Features.Conversations.DTOs;
using MediatR;

namespace LMS.Application.Features.Conversations.Queries.GetMyConversations
{
    public class GetMyConversationsQuery : IRequest<Result<PagginatedResult<ConversationDto>>>
    {
        public int PageNumber { get; set; } = PagginatedResult<ConversationDto>.DefaultPageNumber;
        public int PageSize { get; set; } = PagginatedResult<ConversationDto>.DefaultPageSize;
    }
}
