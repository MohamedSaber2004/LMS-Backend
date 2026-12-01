using LMS.API.Services;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Notifications.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Notifications.Commands.MarkAllAsRead
{
    public class MarkAllAsReadCommandHandler
        : IRequestHandler<MarkAllAsReadCommand, Result<MarkAllNotificationsReadResponseDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public MarkAllAsReadCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<MarkAllNotificationsReadResponseDto>> Handle(
            MarkAllAsReadCommand request,
            CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;
            if (userId == Guid.Empty)
            {
                return Result<MarkAllNotificationsReadResponseDto>.Failure(
                    "User",
                    _localizer[LocalizationKeys.ExceptionMessages.Unauthorized].Value,
                    StatusCodes.Status401Unauthorized);
            }

            var now = DateTime.UtcNow;
            var updatedBy = userId.ToString();

            var markedCount = await _context.NotificationRecipients
                .Where(r => r.UserId == userId && !r.IsRead)
                .ExecuteUpdateAsync(
                    setters => setters
                        .SetProperty(r => r.IsRead, true)
                        .SetProperty(r => r.ReadAt, (DateTime?)now)
                        .SetProperty(r => r.UpdatedAt, (DateTime?)now)
                        .SetProperty(r => r.UpdatedBy, updatedBy),
                    cancellationToken);

            var response = new MarkAllNotificationsReadResponseDto
            {
                MarkedCount = markedCount
            };

            return Result<MarkAllNotificationsReadResponseDto>.Success(
                response,
                _localizer[LocalizationKeys.Notifications.MarkedAllRead].Value);
        }
    }
}
