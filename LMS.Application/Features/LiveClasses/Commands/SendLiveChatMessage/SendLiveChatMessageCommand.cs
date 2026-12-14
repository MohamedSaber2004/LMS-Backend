using System;
using LMS.Application.Common.Models;
using LMS.Application.Features.LiveClasses.DTOs;
using LMS.Domain.Enums;
using MediatR;

namespace LMS.Application.Features.LiveClasses.Commands.SendLiveChatMessage
{
    public record SendLiveChatMessageCommand(
        Guid SessionId,
        string? Message,
        MediaKind? MediaType,
        string? FileName) : IRequest<Result<LiveChatMessageDto>>;
}
