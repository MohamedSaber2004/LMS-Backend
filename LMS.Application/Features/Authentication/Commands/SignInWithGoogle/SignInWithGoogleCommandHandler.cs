using System.Text.Json;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Common.Options;
using LMS.Application.Features.Authentication.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using JwtSettings = LMS.Application.Common.Options.JwtSettings;

namespace LMS.Application.Features.Authentication.Commands.SignInWithGoogle
{
    public class SignInWithGoogleCommandHandler : IRequestHandler<SignInWithGoogleCommand, Result<AuthResponseDto>>
    {
        private const string GoogleProvider = "Google";
        private static readonly HttpClient HttpClient = new();
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly ILmsDbContext _context;
        private readonly JwtSettings _jwtSettings;
        private readonly GoogleAuthSettings _googleAuthSettings;
        private readonly IStringLocalizer<Messages> _localizer;

        public SignInWithGoogleCommandHandler(
            UserManager<ApplicationUser> userManager,
            IJwtTokenService jwtTokenService,
            ILmsDbContext context,
            IOptions<JwtSettings> jwtOptions,
            IOptions<GoogleAuthSettings> googleAuthOptions,
            IStringLocalizer<Messages> localizer)
        {
            _userManager = userManager;
            _jwtTokenService = jwtTokenService;
            _context = context;
            _jwtSettings = jwtOptions?.Value ?? new JwtSettings();
            _googleAuthSettings = googleAuthOptions?.Value ?? new GoogleAuthSettings();
            _localizer = localizer;
        }

        public async Task<Result<AuthResponseDto>> Handle(SignInWithGoogleCommand request, CancellationToken cancellationToken)
        {
            var tokenResponse = await HttpClient.GetAsync(
                $"https://oauth2.googleapis.com/tokeninfo?id_token={Uri.EscapeDataString(request.Token)}",
                cancellationToken);
            using var doc = JsonDocument.Parse(await tokenResponse.Content.ReadAsStringAsync(cancellationToken));
            var root = doc.RootElement;

            var email = root.GetProperty("email").GetString()!.Trim();
            var subject = root.GetProperty("sub").GetString()!;

            var user = await _userManager.FindByEmailAsync(email);

            if (user == null || user.IsDeleted || !user.IsActive)
            {
                throw new UnAuthorizedException(LocalizationKeys.Authentication.InvalidCredentials);
            }

            var existingLogins = await _userManager.GetLoginsAsync(user);
            if (!existingLogins.Any(l => l.LoginProvider == GoogleProvider && l.ProviderKey == subject))
            {
                await _userManager.AddLoginAsync(user, new UserLoginInfo(GoogleProvider, subject, GoogleProvider));
            }

            var roles = await _userManager.GetRolesAsync(user);
            var now = DateTime.UtcNow;

            if (roles.Any(r => string.Equals(r, nameof(UserType.Learner), StringComparison.OrdinalIgnoreCase)))
            {
                await DeviceLimitPolicy.EnsureDeviceSlotAvailableAsync(
                    _context, user.Id, request.DeviceId, now, cancellationToken, request.DeviceName, request.DeviceType, request.IsMobile);
            }

            var accessToken = await _jwtTokenService.GenerateAccessToken(user, roles, cancellationToken);
            var refreshToken = _jwtTokenService.GenerateRefreshToken(user);

            var refreshDays = _jwtSettings.RefreshTokenExpiryDays > 0 ? _jwtSettings.RefreshTokenExpiryDays : 30;
            var refreshTokenExpiry = now.AddDays(refreshDays);

            var userRefreshToken = UserRefreshToken.Create(user.Id, refreshToken, refreshTokenExpiry);
            await _context.UserRefreshTokens.AddAsync(userRefreshToken, cancellationToken);
            await FcmTokenHelper.UpsertAsync(
                _context, user.Id, request.DeviceToken, request.Platform, request.DeviceId, now, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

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
