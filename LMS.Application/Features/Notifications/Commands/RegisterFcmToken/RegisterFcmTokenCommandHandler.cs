using LMS.API.Services;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Localization;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Notifications.Commands.RegisterFcmToken
{
    public class RegisterFcmTokenCommandHandler : IRequestHandler<RegisterFcmTokenCommand, Result<bool>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public RegisterFcmTokenCommandHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<bool>> Handle(
            RegisterFcmTokenCommand request,
            CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;
            if (userId == Guid.Empty)
            {
                return Result<bool>.Failure(
                    "User",
                    _localizer[LocalizationKeys.ExceptionMessages.Unauthorized].Value,
                    StatusCodes.Status401Unauthorized);
            }

            await FcmTokenHelper.UpsertAsync(
                _context,
                userId,
                request.FcmDeviceToken,
                request.Platform,
                request.DeviceId,
                DateTime.UtcNow,
                cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(
                true,
                _localizer[LocalizationKeys.Notifications.FcmTokenRegistered].Value);
        }
    }
}
