using LMS.API.Services;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Notifications.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;

namespace LMS.Application.Features.Notifications.Commands.CreateNotification
{
    public class CreateNotificationCommandHandler
        : IRequestHandler<CreateNotificationCommand, Result<CreateNotificationResponseDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly INotificationRealtimeNotifier _realtimeNotifier;
        private readonly IFcmPushService _fcmPushService;
        private readonly IStringLocalizer<Messages> _localizer;
        private readonly ILogger<CreateNotificationCommandHandler> _logger;

        public CreateNotificationCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            INotificationRealtimeNotifier realtimeNotifier,
            IFcmPushService fcmPushService,
            IStringLocalizer<Messages> localizer,
            ILogger<CreateNotificationCommandHandler> logger)
        {
            _context = context;
            _currentUserService = currentUserService;
            _realtimeNotifier = realtimeNotifier;
            _fcmPushService = fcmPushService;
            _localizer = localizer;
            _logger = logger;
        }

        public async Task<Result<CreateNotificationResponseDto>> Handle(
            CreateNotificationCommand request,
            CancellationToken cancellationToken)
        {
            var recipientUserIds = request.UserIds is { Count: > 0 }
                ? request.UserIds.Distinct().ToList()
                : await NotificationAudienceHelper
                    .FilterEligibleUsers(_context, _context.ApplicationUsers.AsNoTracking(), request.Audience)
                    .Select(user => user.Id)
                    .ToListAsync(cancellationToken);

            if (recipientUserIds.Count == 0)
            {
                return Result<CreateNotificationResponseDto>.Failure(
                    nameof(CreateNotificationCommand.Audience),
                    _localizer[LocalizationKeys.Notifications.NoRecipientsFound].Value,
                    StatusCodes.Status400BadRequest);
            }

            var sentByUserId = _currentUserService.UserId == Guid.Empty
                ? (Guid?)null
                : _currentUserService.UserId;

            var notification = Notification.Create(
                request.Title,
                request.Body,
                request.Audience,
                sentByUserId);

            var recipients = recipientUserIds
                .Select(userId => NotificationRecipient.Create(notification.Id, userId))
                .ToList();

            await _context.Notifications.AddAsync(notification, cancellationToken);
            await _context.NotificationRecipients.AddRangeAsync(recipients, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            await BroadcastBestEffortAsync(notification, recipientUserIds);
            await SendPushBestEffortAsync(notification, recipientUserIds);

            var response = new CreateNotificationResponseDto
            {
                NotificationId = notification.Id,
                RecipientCount = recipients.Count
            };

            return Result<CreateNotificationResponseDto>.Success(
                response,
                _localizer[LocalizationKeys.Notifications.SentSuccess].Value,
                StatusCodes.Status201Created);
        }

        private async Task BroadcastBestEffortAsync(
            Notification notification,
            IReadOnlyCollection<Guid> recipientUserIds)
        {
            try
            {
                var payload = new NotificationRealtimePayloadDto
                {
                    Id = notification.Id,
                    Title = notification.Title,
                    Body = notification.Body,
                    CreatedAt = DateTimeHelper.EnsureUtc(notification.CreatedAt)
                };

                await _realtimeNotifier.NotifyUsersAsync(recipientUserIds, payload, CancellationToken.None);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogWarning(
                    ex,
                    "Failed to broadcast notification {NotificationId} over SignalR",
                    notification.Id);
            }
        }

        private async Task SendPushBestEffortAsync(
            Notification notification,
            IReadOnlyCollection<Guid> recipientUserIds)
        {
            try
            {
                var data = new Dictionary<string, string>
                {
                    ["notificationId"] = notification.Id.ToString(),
                    ["createdAt"] = DateTimeHelper.FormatUtc(notification.CreatedAt)
                };

                await _fcmPushService.SendToUsersAsync(
                    recipientUserIds,
                    notification.Title,
                    notification.Body,
                    data,
                    CancellationToken.None);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogWarning(
                    ex,
                    "Failed to send FCM push for notification {NotificationId}",
                    notification.Id);
            }
        }
    }
}
