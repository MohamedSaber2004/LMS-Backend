using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Authentication.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using JwtSettings = LMS.Application.Common.Options.JwtSettings;

namespace LMS.Application.Features.Authentication.Commands.Login
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<AuthResponseDto>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly ILmsDbContext _context;
        private readonly JwtSettings _jwtSettings;
        private readonly IStringLocalizer<Messages> _localizer;

        public LoginCommandHandler(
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

        public async Task<Result<AuthResponseDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null || user.IsDeleted || !user.IsActive)
            {
                throw new UnAuthorizedException(LocalizationKeys.Authentication.InvalidCredentials);
            }

            await _userManager.ResetAccessFailedCountAsync(user);

            var roles = await _userManager.GetRolesAsync(user);
            var now = DateTime.UtcNow;
            await DeviceLimitPolicy.EnsureDeviceSlotAvailableAsync(
                _context, user.Id, request.DeviceId, now, cancellationToken, request.DeviceName, request.DeviceType, request.IsMobile);
            var accessToken = await _jwtTokenService.GenerateAccessToken(user, roles, cancellationToken);
            var refreshToken = _jwtTokenService.GenerateRefreshToken(user);

            var refreshDays = _jwtSettings.RefreshTokenExpiryDays > 0 ? _jwtSettings.RefreshTokenExpiryDays : 30;
            var refreshTokenExpiry = now.AddDays(refreshDays);

            var userRefreshToken = UserRefreshToken.Create(user.Id, refreshToken, refreshTokenExpiry);
            await _context.UserRefreshTokens.AddAsync(userRefreshToken, cancellationToken);
            await LMS.Application.Common.Helpers.FcmTokenHelper.UpsertAsync(
                _context, user.Id, request.FcmDeviceToken, request.Platform, request.DeviceId, now, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            var isLearner = roles.Any(r => string.Equals(r, nameof(UserType.Learner), StringComparison.OrdinalIgnoreCase));
            if (isLearner)
            {
                var hasLearner = await _context.Learners.IgnoreQueryFilters()
                    .AnyAsync(l => l.UserId == user.Id, cancellationToken);
                if (!hasLearner)
                {
                    await _context.Learners.AddAsync(Learner.Create(user.Id), cancellationToken);
                    await _context.SaveChangesAsync(cancellationToken);
                }
            }

            var isInstructor = roles.Any(r => string.Equals(r, nameof(UserType.Instructor), StringComparison.OrdinalIgnoreCase));
            var isEmailVerified = user.EmailConfirmed;

            var access = await InstructorAccessEvaluator.EvaluateAsync(
                _context, user.Id, isInstructor, isEmailVerified, cancellationToken);

            var response = new AuthResponseDto(
                user.Id,
                user.Email ?? string.Empty,
                user.FullName,
                roles,
                accessToken,
                refreshToken,
                refreshTokenExpiry,
                isEmailVerified,
                access.IsApproved,
                access.CanAccessDashboard,
                access.ApplicationStatus,
                access.RequiresOnboarding,
                access.OnboardingCompleted,
                access.OnboardingPendingQuestions);

            return Result<AuthResponseDto>.Success(
                response,
                _localizer[LocalizationKeys.Authentication.LoginSuccess].Value);
        }
    }
}
