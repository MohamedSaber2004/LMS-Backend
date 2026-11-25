using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Common.Options;
using LMS.Application.Features.Authentication.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace LMS.Application.Features.Authentication.Commands.RefreshToken
{
    public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, Result<AuthResponseDto>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly ILmsDbContext _context;
        private readonly JwtSettings _jwtSettings;
        private readonly IStringLocalizer<Messages> _localizer;

        public RefreshTokenCommandHandler(
            UserManager<ApplicationUser> userManager,
            IJwtTokenService jwtTokenService,
            ILmsDbContext context,
            IOptions<JwtSettings> jwtOptions,
            IStringLocalizer<Messages> localizer)
        {
            _userManager = userManager;
            _jwtTokenService = jwtTokenService;
            _context = context;
            _jwtSettings = jwtOptions?.Value ?? new JwtSettings();
            _localizer = localizer;
        }

        public async Task<Result<AuthResponseDto>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            var storedToken = await _context.UserRefreshTokens
                .FirstOrDefaultAsync(token => token.Token == request.RefreshToken, cancellationToken)
                ?? throw new UnAuthorizedException(LocalizationKeys.ExceptionMessages.TokenInvalid);

            var user = await _userManager.FindByIdAsync(storedToken.UserId.ToString())
                ?? throw new UnAuthorizedException();

            try
            {
                await DeviceLimitPolicy.EnsureRefreshDeviceAllowedAsync(
                    _context, user.Id, request.DeviceId, DateTime.UtcNow, cancellationToken, request.DeviceName, request.DeviceType, request.IsMobile);
            }
            catch (ForbiddenException)
            {
                storedToken.Revoke();
                await _context.SaveChangesAsync(cancellationToken);
                throw;
            }

            storedToken.Revoke();

            var roles = await _userManager.GetRolesAsync(user);
            var accessToken = await _jwtTokenService.GenerateAccessToken(user, roles, cancellationToken);
            var refreshToken = _jwtTokenService.GenerateRefreshToken(user);

            var refreshDays = _jwtSettings.RefreshTokenExpiryDays > 0 ? _jwtSettings.RefreshTokenExpiryDays : 30;
            var refreshTokenExpiry = DateTime.UtcNow.AddDays(refreshDays);

            var newRefreshToken = UserRefreshToken.Create(user.Id, refreshToken, refreshTokenExpiry);
            await _context.UserRefreshTokens.AddAsync(newRefreshToken, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            var isInstructor = roles.Any(r => string.Equals(r, nameof(UserType.Instructor), StringComparison.OrdinalIgnoreCase));
            InstructorApplicationStatus? appStatus = null;
            var isApproved = false;
            var isEmailVerified = user.EmailConfirmed;

            if (isInstructor)
            {
                var application = await _context.InstructorApplications
                    .AsNoTracking()
                    .Where(a => a.Instructor.UserId == user.Id)
                    .Select(a => new { a.Status })
                    .FirstOrDefaultAsync(cancellationToken);

                appStatus = application?.Status;
                isApproved = application?.Status == InstructorApplicationStatus.Approved;
            }
            else
            {
                isApproved = true;
            }

            var canAccessDashboard = isEmailVerified && isApproved;

            var response = new AuthResponseDto(
                user.Id,
                user.Email ?? string.Empty,
                user.FullName,
                roles,
                accessToken,
                refreshToken,
                refreshTokenExpiry,
                isEmailVerified,
                isApproved,
                canAccessDashboard,
                appStatus);

            return Result<AuthResponseDto>.Success(
                response,
                _localizer[LocalizationKeys.Authentication.RefreshTokenSuccess].Value);
        }
    }
}
