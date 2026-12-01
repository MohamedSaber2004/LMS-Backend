using LMS.API.Services;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Notifications.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Notifications.Commands.MarkAsRead
{
    public class MarkAsReadCommandHandler
        : IRequestHandler<MarkAsReadCommand, Result<MarkNotificationReadResponseDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public MarkAsReadCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<MarkNotificationReadResponseDto>> Handle(
            MarkAsReadCommand request,
            CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;
            if (userId == Guid.Empty)
            {
                return Result<MarkNotificationReadResponseDto>.Failure(
                    "User",
                    _localizer[LocalizationKeys.ExceptionMessages.Unauthorized].Value,
                    StatusCodes.Status401Unauthorized);
            }

            var recipient = await _context.NotificationRecipients
                .FirstOrDefaultAsync(
                    r => r.NotificationId == request.NotificationId
                         && r.UserId == userId
                         && !r.Notification.IsDeleted,
                    cancellationToken);

            if (recipient is null)
            {
                return Result<MarkNotificationReadResponseDto>.Failure(
                    nameof(MarkAsReadCommand.NotificationId),
                    _localizer[LocalizationKeys.Notifications.NotFound].Value,
                    StatusCodes.Status404NotFound);
            }

            if (recipient.MarkAsRead())
            {
                await _context.SaveChangesAsync(cancellationToken);
            }

            var response = new MarkNotificationReadResponseDto
            {
                NotificationId = recipient.NotificationId,
                IsRead = recipient.IsRead,
                ReadAt = recipient.ReadAt!.Value
            };

            return Result<MarkNotificationReadResponseDto>.Success(
                response,
                _localizer[LocalizationKeys.Notifications.MarkedRead].Value);
        }
    }
}
