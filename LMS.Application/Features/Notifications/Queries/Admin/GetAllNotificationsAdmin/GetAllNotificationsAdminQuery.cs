using LMS.Application.Common.Models;
using LMS.Application.Features.Notifications.DTOs;
using LMS.Domain.Enums;
using MediatR;

namespace LMS.Application.Features.Notifications.Queries.Admin.GetAllNotificationsAdmin
{
    public class GetAllNotificationsAdminQuery : IRequest<Result<PagginatedResult<AdminNotificationDto>>>
    {
        public NotificationAudience? Audience { get; set; }
        public string? Search { get; set; }
        public int PageNumber { get; set; } = PagginatedResult<AdminNotificationDto>.DefaultPageNumber;
        public int PageSize { get; set; } = PagginatedResult<AdminNotificationDto>.DefaultPageSize;
    }
}
