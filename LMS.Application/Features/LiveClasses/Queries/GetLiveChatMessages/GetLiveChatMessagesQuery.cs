using System;
using System.Collections.Generic;
using LMS.Application.Common.Models;
using LMS.Application.Features.LiveClasses.DTOs;
using MediatR;

namespace LMS.Application.Features.LiveClasses.Queries.GetLiveChatMessages
{
    public record GetLiveChatMessagesQuery(Guid SessionId) : IRequest<Result<List<LiveChatMessageDto>>>;
}
