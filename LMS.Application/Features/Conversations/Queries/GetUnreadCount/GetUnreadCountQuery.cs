using LMS.Application.Common.Models;
using LMS.Application.Features.Conversations.DTOs;
using MediatR;

namespace LMS.Application.Features.Conversations.Queries.GetUnreadCount
{
    public class GetUnreadCountQuery : IRequest<Result<UnreadCountDto>>
    {
    }
}
