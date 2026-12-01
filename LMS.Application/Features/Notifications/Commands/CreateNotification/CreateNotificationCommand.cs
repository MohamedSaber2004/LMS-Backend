using LMS.Application.Common.Models;
using LMS.Application.Features.Notifications.DTOs;
using LMS.Domain.Enums;
using MediatR;

namespace LMS.Application.Features.Notifications.Commands.CreateNotification
{
    public class CreateNotificationCommand : IRequest<Result<CreateNotificationResponseDto>>
    {
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public NotificationAudience Audience { get; set; }
        public IReadOnlyCollection<Guid>? UserIds { get; set; }
    }
}
