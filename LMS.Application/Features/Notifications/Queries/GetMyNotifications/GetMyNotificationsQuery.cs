using LMS.Application.Common.Models;
using LMS.Application.Features.Notifications.DTOs;
using MediatR;

namespace LMS.Application.Features.Notifications.Queries.GetMyNotifications
{
    public class GetMyNotificationsQuery : IRequest<Result<MyNotificationsResponseDto>>
    {
        public bool? IsRead { get; set; }
        public int PageNumber { get; set; } = PagginatedResult<MyNotificationDto>.DefaultPageNumber;
        public int PageSize { get; set; } = PagginatedResult<MyNotificationDto>.DefaultPageSize;
    }
}
