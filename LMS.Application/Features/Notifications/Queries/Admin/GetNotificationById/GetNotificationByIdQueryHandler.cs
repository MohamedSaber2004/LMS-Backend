using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Notifications.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Notifications.Queries.Admin.GetNotificationById
{
    public class GetNotificationByIdQueryHandler
        : IRequestHandler<GetNotificationByIdQuery, Result<AdminNotificationDetailDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetNotificationByIdQueryHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<AdminNotificationDetailDto>> Handle(
            GetNotificationByIdQuery request,
            CancellationToken cancellationToken)
        {
            var dto = await _context.Notifications
                .AsNoTracking()
                .Where(n => n.Id == request.Id)
                .Select(n => new AdminNotificationDetailDto
                {
                    Id = n.Id,
                    Title = n.Title,
                    Body = n.Body,
                    Audience = n.Audience,
                    RecipientCount = n.Recipients.Count(),
                    ReadCount = n.Recipients.Count(r => r.IsRead),
                    UnreadCount = n.Recipients.Count(r => !r.IsRead),
                    SentByUserId = n.SentByUserId,
                    SentByName = n.SentByUser != null ? n.SentByUser.FullName : null,
                    CreatedAt = n.CreatedAt
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (dto is null)
            {
                return Result<AdminNotificationDetailDto>.Failure(
                    nameof(GetNotificationByIdQuery.Id),
                    _localizer[LocalizationKeys.Notifications.NotFound].Value,
                    StatusCodes.Status404NotFound);
            }

            return Result<AdminNotificationDetailDto>.Success(
                dto,
                _localizer[LocalizationKeys.Notifications.DetailsRetrieved].Value);
        }
    }
}
