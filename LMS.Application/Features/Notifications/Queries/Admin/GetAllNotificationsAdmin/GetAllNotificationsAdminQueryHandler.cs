using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Notifications.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Notifications.Queries.Admin.GetAllNotificationsAdmin
{
    public class GetAllNotificationsAdminQueryHandler
        : IRequestHandler<GetAllNotificationsAdminQuery, Result<PagginatedResult<AdminNotificationDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetAllNotificationsAdminQueryHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<PagginatedResult<AdminNotificationDto>>> Handle(
            GetAllNotificationsAdminQuery request,
            CancellationToken cancellationToken)
        {
            var pageNumber = request.PageNumber < 1
                ? PagginatedResult<AdminNotificationDto>.DefaultPageNumber
                : request.PageNumber;

            var pageSize = request.PageSize < 1
                ? PagginatedResult<AdminNotificationDto>.DefaultPageSize
                : Math.Min(request.PageSize, PagginatedResult<AdminNotificationDto>.MaxPageSize);

            var query = _context.Notifications.AsNoTracking();

            if (request.Audience.HasValue)
            {
                query = query.Where(n => n.Audience == request.Audience.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                query = query.Where(n => n.Title.Contains(search));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(n => n.CreatedAt)
                .ThenByDescending(n => n.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(n => new AdminNotificationDto
                {
                    Id = n.Id,
                    Title = n.Title,
                    Body = n.Body,
                    Audience = n.Audience,
                    RecipientCount = n.Recipients.Count(),
                    SentByUserId = n.SentByUserId,
                    SentByName = n.SentByUser != null ? n.SentByUser.FullName : null,
                    CreatedAt = n.CreatedAt
                })
                .ToListAsync(cancellationToken);

            var result = PagginatedResult<AdminNotificationDto>.Create(items, totalCount, pageNumber, pageSize);

            return Result<PagginatedResult<AdminNotificationDto>>.Success(
                result,
                _localizer[LocalizationKeys.Notifications.Retrieved].Value);
        }
    }
}
