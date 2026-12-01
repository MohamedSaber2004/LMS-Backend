using LMS.API.Services;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Notifications.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Notifications.Queries.GetMyNotifications
{
    public class GetMyNotificationsQueryHandler
        : IRequestHandler<GetMyNotificationsQuery, Result<MyNotificationsResponseDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetMyNotificationsQueryHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<MyNotificationsResponseDto>> Handle(
            GetMyNotificationsQuery request,
            CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;
            if (userId == Guid.Empty)
            {
                return Result<MyNotificationsResponseDto>.Failure(
                    "User",
                    _localizer[LocalizationKeys.ExceptionMessages.Unauthorized].Value,
                    StatusCodes.Status401Unauthorized);
            }

            var pageNumber = request.PageNumber < 1
                ? PagginatedResult<MyNotificationDto>.DefaultPageNumber
                : request.PageNumber;

            var pageSize = request.PageSize < 1
                ? PagginatedResult<MyNotificationDto>.DefaultPageSize
                : Math.Min(request.PageSize, PagginatedResult<MyNotificationDto>.MaxPageSize);

            var baseQuery = _context.NotificationRecipients
                .AsNoTracking()
                .Where(r => r.UserId == userId && !r.Notification.IsDeleted);

            var unreadCount = await baseQuery.CountAsync(r => !r.IsRead, cancellationToken);

            var filteredQuery = request.IsRead.HasValue
                ? baseQuery.Where(r => r.IsRead == request.IsRead.Value)
                : baseQuery;

            var totalCount = await filteredQuery.CountAsync(cancellationToken);

            var items = await filteredQuery
                .OrderByDescending(r => r.Notification.CreatedAt)
                .ThenByDescending(r => r.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new MyNotificationDto
                {
                    Id = r.NotificationId,
                    Title = r.Notification.Title,
                    Body = r.Notification.Body,
                    IsRead = r.IsRead,
                    ReadAt = r.ReadAt,
                    CreatedAt = r.Notification.CreatedAt
                })
                .ToListAsync(cancellationToken);

            var response = new MyNotificationsResponseDto
            {
                UnreadCount = unreadCount,
                Items = PagginatedResult<MyNotificationDto>.Create(items, totalCount, pageNumber, pageSize)
            };

            return Result<MyNotificationsResponseDto>.Success(
                response,
                _localizer[LocalizationKeys.Notifications.Retrieved].Value);
        }
    }
}
