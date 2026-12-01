using LMS.Application.Common.Models;
using LMS.Application.Features.Notifications.DTOs;
using MediatR;

namespace LMS.Application.Features.Notifications.Commands.MarkAsRead
{
    public class MarkAsReadCommand : IRequest<Result<MarkNotificationReadResponseDto>>
    {
        public Guid NotificationId { get; set; }
    }
}
