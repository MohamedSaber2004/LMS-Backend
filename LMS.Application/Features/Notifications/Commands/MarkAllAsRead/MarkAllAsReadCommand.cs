using LMS.Application.Common.Models;
using LMS.Application.Features.Notifications.DTOs;
using MediatR;

namespace LMS.Application.Features.Notifications.Commands.MarkAllAsRead
{
    public class MarkAllAsReadCommand : IRequest<Result<MarkAllNotificationsReadResponseDto>>
    {
    }
}
