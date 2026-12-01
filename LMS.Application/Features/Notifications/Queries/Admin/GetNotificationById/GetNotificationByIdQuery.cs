using LMS.Application.Common.Models;
using LMS.Application.Features.Notifications.DTOs;
using MediatR;

namespace LMS.Application.Features.Notifications.Queries.Admin.GetNotificationById
{
    public class GetNotificationByIdQuery : IRequest<Result<AdminNotificationDetailDto>>
    {
        public Guid Id { get; set; }
    }
}
