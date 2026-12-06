using Asp.Versioning;
using LMS.API.Routes.V1;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Models;
using LMS.Application.Features.Authentication.Commands.ChangetPassword;
using LMS.Application.Features.Authentication.Commands.DeleteAccount;
using LMS.Application.Features.Authentication.Commands.ForgetPassword;
using LMS.Application.Features.Authentication.Commands.Login;
using LMS.Application.Features.Authentication.Commands.Logout;
using LMS.Application.Features.Authentication.Commands.RefreshToken;
using LMS.Application.Features.Authentication.Commands.Register;
using LMS.Application.Features.Authentication.Commands.ResendOtp;
using LMS.Application.Features.Authentication.Commands.ResetPassword;
using LMS.Application.Features.Authentication.Commands.SignInWithGoogle;
using LMS.Application.Features.Authentication.Commands.UpdateUserInformation;
using LMS.Application.Features.Authentication.Commands.UpdateUserLanguage;
using LMS.Application.Features.Authentication.Commands.VerifyOtp;
using LMS.Application.Features.Authentication.DTOs;
using LMS.Application.Features.Authentication.Queries.GetUserProfile;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Public (login, register, password and OTP flows) · Any authenticated user (profile, logout, change password, delete account)]
    /// Identity entry points: token issuing, email verification, password reset and the caller's own account.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Authentication.Base)]
    [Tags("Authentication")]
    public class AuthenticationController : BaseController
    {
        /// <summary>
        /// Login a user and return an authentication token. A learner with an active subscription
        /// is limited to 2 distinct devices (identified by the <c>X-Device-Id</c> header holding a
        /// GUID stored on the device): when both slots are active, a third device is refused.
        /// Logging out does not free a device slot; a device stops counting after the configured
        /// inactivity window, or an administrator removes it.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost]
        [Route(ApiRoutes.Authentication.Login)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Login([FromBody] LoginCommand command, CancellationToken cancellationToken)
        {
            command.DeviceId = Request.Headers["X-Device-Id"].FirstOrDefault()?.Trim();
            var (deviceName, deviceType, isMobile) = ResolveDeviceInfo();
            command.DeviceName = deviceName;
            command.DeviceType = deviceType;
            command.IsMobile = isMobile;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Signs in an existing user using a Google ID token, returning JWT access/refresh tokens and role-based access flags.
        /// </summary>
        /// <remarks>
        /// Only existing users can sign in with Google. Evaluates email verification, instructor approval, and onboarding status identically to the standard login endpoint.
        /// </remarks>
        /// <param name="command">The Google sign-in request containing the ID token and optional device/FCM info.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>An <see cref="AuthResponseDto"/> containing tokens, user info, and access state flags.</returns>
        [AllowAnonymous]
        [HttpPost]
        [Route(ApiRoutes.Authentication.SignInWithGoogle)]
        [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> SignInWithGoogle([FromBody] SignInWithGoogleCommand command, CancellationToken cancellationToken)
        {
            command.DeviceId = Request.Headers["X-Device-Id"].FirstOrDefault()?.Trim();
            var (deviceName, deviceType, isMobile) = ResolveDeviceInfo();
            command.DeviceName = deviceName;
            command.DeviceType = deviceType;
            command.IsMobile = isMobile;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Register a learner or submit an instructor application for admin approval.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Route(ApiRoutes.Authentication.Register)]
        [ProducesResponseType(typeof(ApiResponse<RegisterResponseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<RegisterResponseDto>), StatusCodes.Status202Accepted)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register([FromBody] RegisterCommand command, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Request a verification code to reset a forgotten password.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost]
        [Route(ApiRoutes.Authentication.ForgotPassword)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgetPasswordCommand command, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Resend a verification code to user email. Rate-limited to once every 30 seconds per user.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost]
        [Route(ApiRoutes.Authentication.ResendOtp)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status429TooManyRequests)]
        public async Task<IActionResult> ResendOtp([FromBody] ResendOtpCommand command, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Verify a verification code (shared by password reset and instructor registration email confirmation).
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost]
        [Route(ApiRoutes.Authentication.VerifyOtp)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpCommand command, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Reset a forgotten password using the verification code sent to the user email.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost]
        [Route(ApiRoutes.Authentication.ResetPassword)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordCommand command, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Refresh an expired access token using a valid refresh token. A learner with an active
        /// subscription must send the <c>X-Device-Id</c> header of a device that is still registered
        /// for the account; a device removed by an administrator is refused and the refresh token is revoked.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost]
        [Route(ApiRoutes.Authentication.RefreshToken)]
        [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenCommand command, CancellationToken cancellationToken)
        {
            command.DeviceId = Request.Headers["X-Device-Id"].FirstOrDefault()?.Trim();
            var (deviceName, deviceType, isMobile) = ResolveDeviceInfo();
            command.DeviceName = deviceName;
            command.DeviceType = deviceType;
            command.IsMobile = isMobile;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Change the password of the authenticated user.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [Authorize]
        [HttpPost]
        [Route(ApiRoutes.Authentication.ChangePassword)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordCommand command, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Log out the authenticated user and revoke the supplied or all active refresh tokens.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [Authorize]
        [HttpPost]
        [Route(ApiRoutes.Authentication.Logout)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Logout([FromBody] LogoutCommand command, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Soft-delete the authenticated user's account.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [Authorize]
        [HttpDelete]
        [Route(ApiRoutes.Authentication.DeleteAccount)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> DeleteAccount([FromBody] DeleteAccountCommand command, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Update the authenticated user's information.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [Authorize]
        [HttpPut]
        [Route(ApiRoutes.Authentication.UpdateUserInformation)]
        [ProducesResponseType(typeof(ApiResponse<UserProfileDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateUserInformation([FromBody] UpdateUserInformationCommand command, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Get the authenticated user's profile.
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [Authorize]
        [HttpGet]
        [Route(ApiRoutes.Authentication.GetUserProfile)]
        [ProducesResponseType(typeof(ApiResponse<UserProfileDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetUserProfile(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetUserProfileQuery(), cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Update the authenticated user's preferred language.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [Authorize]
        [HttpPut]
        [Route(ApiRoutes.Authentication.UpdateLanguage)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateLanguage([FromBody] UpdateUserLanguageCommand command, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        private (string DeviceName, string DeviceType, bool IsMobile) ResolveDeviceInfo()
        {
            var userAgent = Request.Headers.UserAgent.ToString();
            var parsed = UserAgentParser.Parse(userAgent);

            var headerDeviceName = Request.Headers["X-Device-Name"].FirstOrDefault()?.Trim();
            var headerDeviceType = Request.Headers["X-Device-Type"].FirstOrDefault()?.Trim();

            var deviceName = !string.IsNullOrWhiteSpace(headerDeviceName)
                ? headerDeviceName
                : parsed.DeviceName;

            var isMobile = !string.IsNullOrWhiteSpace(headerDeviceType)
                ? string.Equals(headerDeviceType, "Mobile", StringComparison.OrdinalIgnoreCase)
                : parsed.IsMobile;

            var deviceType = !string.IsNullOrWhiteSpace(headerDeviceType)
                ? (isMobile ? "Mobile" : headerDeviceType)
                : parsed.DeviceType;

            return (deviceName, deviceType, isMobile);
        }
    }
}
