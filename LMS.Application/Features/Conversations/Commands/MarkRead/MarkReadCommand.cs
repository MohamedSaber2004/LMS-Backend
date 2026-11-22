using LMS.Application.Common.Models;
using LMS.Application.Features.Conversations.DTOs;
using MediatR;

namespace LMS.Application.Features.Conversations.Commands.MarkRead
{
    public class MarkReadCommand : IRequest<Result<ReadChangedDto>>
    {
        public Guid ConversationId { get; set; }
        public long LastReadSeq { get; set; }
    }
}
