using System.Security.Cryptography;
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
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using JwtSettings = LMS.Application.Common.Options.JwtSettings;

namespace LMS.Application.Features.Authentication.Commands.Register
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<RegisterResponseDto>>
    {
        private const int CertificateFilePlace = (int)MediaKind.Document;
        private const int IntroVideoFilePlace = (int)MediaKind.Video;

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILmsDbContext _context;
        private readonly IFileValidator _fileValidator;
        private readonly IVideoValidator _videoValidator;
        private readonly IEmailService _emailService;
        private readonly IUserAccountDeletionService _accountDeletionService;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly JwtSettings _jwtSettings;
        private readonly EmailSettings _emailSettings;
        private readonly IStringLocalizer<Messages> _localizer;

        public RegisterCommandHandler(
            UserManager<ApplicationUser> userManager,
            ILmsDbContext context,
            IFileValidator fileValidator,
            IVideoValidator videoValidator,
            IEmailService emailService,
            IUserAccountDeletionService accountDeletionService,
            IJwtTokenService jwtTokenService,
            IOptions<JwtSettings> jwtOptions,
            IOptions<EmailSettings> emailOptions,
            IStringLocalizer<Messages> localizer)
        {
            _userManager = userManager;
            _context = context;
            _fileValidator = fileValidator;
            _videoValidator = videoValidator;
            _emailService = emailService;
            _accountDeletionService = accountDeletionService;
            _jwtTokenService = jwtTokenService;
            _jwtSettings = jwtOptions?.Value ?? new JwtSettings();
            _emailSettings = emailOptions?.Value ?? new EmailSettings();
            _localizer = localizer;
        }

        public async Task<Result<RegisterResponseDto>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var isInstructor = request.Role == UserType.Instructor;
            var email = request.Email.Trim();

            var existingUser = await _userManager.FindByEmailAsync(email);
            existingUser ??= await _userManager.FindByNameAsync(email);
            if (existingUser is not null && existingUser.IsDeleted)
            {
                await _accountDeletionService.HardDeleteUserAsync(existingUser.Id, cancellationToken);
            }

            var uploadedFiles = new List<UploadedFile>();

            if (isInstructor)
            {
                uploadedFiles.AddRange(await UploadCertificatesAsync(request.Certificates, cancellationToken));
                uploadedFiles.AddRange(await UploadIntroVideoAsync(request.IntroVideo, cancellationToken));
            }

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                PhoneNumber = PhoneNumberValidationHelper.Normalize(request.PhoneNumber),
                CountryId = request.CountryId,
                EmailConfirmed = false,
                IsActive = true
            };
            user.SetFullName(request.FullName.Trim());
            user.SetLanguage(Language.En);

            var createResult = await _userManager.CreateAsync(user, request.Password);
            if (!createResult.Succeeded)
            {
                await CleanupFilesAsync(uploadedFiles);
                return BuildIdentityFailure(createResult);
            }

            if (!isInstructor)
            {
                var roleResult = await _userManager.AddToRoleAsync(user, nameof(UserType.Learner));
                if (!roleResult.Succeeded)
                {
                    await DeleteUserAsync(user);
                    return BuildIdentityFailure(roleResult);
                }

                try
                {
                    await _context.Learners.AddAsync(Learner.Create(user.Id, request.HourlyRate), cancellationToken);
                    await _context.SaveChangesAsync(cancellationToken);
                }
                catch
                {
                    await DeleteUserAsync(user);
                    throw;
                }

                var learnerResponse = new RegisterResponseDto(
                    user.Id,
                    user.Email!,
                    user.FullName,
                    UserType.Learner,
                    requiresApproval: false);

                return Result<RegisterResponseDto>.Success(
                    learnerResponse,
                    _localizer[LocalizationKeys.Authentication.RegistrationSuccess].Value,
                    StatusCodes.Status201Created);
            }

            // The role row is what the admin user list reads, so an applicant carries it from registration.
            // It grants nothing on its own: login refuses an account the admin has not activated yet.
            var instructorRoleResult = await _userManager.AddToRoleAsync(user, nameof(UserType.Instructor));
            if (!instructorRoleResult.Succeeded)
            {
                await DeleteUserAsync(user);
                await CleanupFilesAsync(uploadedFiles);
                return BuildIdentityFailure(instructorRoleResult);
            }

            InstructorApplication application;
            try
            {
                var instructor = Instructor.Create(
                    user.Id,
                    request.Specialization!.Trim(),
                    request.Bio!.Trim(),
                    request.YearsOfExperience!.Value,
                    request.Education!.Trim(),
                    NormalizeOptional(request.LinkedInUrl),
                    request.HourlyRate!.Value);

                foreach (var file in uploadedFiles)
                {
                    instructor.AddCertificate(InstructorCertificate.Create(
                        instructor.Id,
                        file.Path,
                        file.OriginalFileName,
                        file.Type));
                }

                application = InstructorApplication.Create(instructor.Id, request.HourlyRate!.Value);

                await _context.Instructors.AddAsync(instructor, cancellationToken);
                await _context.InstructorApplications.AddAsync(application, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                await DeleteUserAsync(user);
                await CleanupFilesAsync(uploadedFiles);
                throw;
            }

            try
            {
                await SendVerificationEmailAsync(user, cancellationToken);
            }
            catch
            {
                await DeleteUserAsync(user);
                await CleanupFilesAsync(uploadedFiles);
                throw;
            }

            var roles = new List<string> { nameof(UserType.Instructor) };
            var accessToken = await _jwtTokenService.GenerateAccessToken(user, roles, cancellationToken);
            var refreshToken = _jwtTokenService.GenerateRefreshToken(user);

            var refreshDays = _jwtSettings.RefreshTokenExpiryDays > 0 ? _jwtSettings.RefreshTokenExpiryDays : 30;
            var refreshTokenExpiry = DateTime.UtcNow.AddDays(refreshDays);

            var userRefreshToken = UserRefreshToken.Create(user.Id, refreshToken, refreshTokenExpiry);
            await _context.UserRefreshTokens.AddAsync(userRefreshToken, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            var instructorResponse = new RegisterResponseDto(
                user.Id,
                user.Email!,
                user.FullName,
                UserType.Instructor,
                requiresApproval: true,
                instructorApplicationId: application.Id,
                accessToken: accessToken,
                refreshToken: refreshToken,
                refreshTokenExpiration: refreshTokenExpiry,
                isEmailVerified: false,
                isApproved: false,
                canAccessDashboard: false,
                applicationStatus: InstructorApplicationStatus.Pending);

            return Result<RegisterResponseDto>.Success(
                instructorResponse,
                _localizer[LocalizationKeys.Authentication.InstructorRegistrationPending].Value,
                StatusCodes.Status202Accepted);
        }

        private async Task SendVerificationEmailAsync(ApplicationUser user, CancellationToken cancellationToken)
        {
            var code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
            var expiryMinutes = _emailSettings.VerificationCodeExpiryMinutes > 0
                ? _emailSettings.VerificationCodeExpiryMinutes
                : 10;

            user.SetVerificationCode(code, DateTime.UtcNow.AddMinutes(expiryMinutes));
            await _userManager.UpdateAsync(user);

            var subject = _localizer[LocalizationKeys.Authentication.RegistrationCodeEmailSubject].Value;
            var message = _localizer[LocalizationKeys.Authentication.RegistrationCodeEmailBody].Value;
            var defaultUserName = _localizer[LocalizationKeys.Authentication.DefaultUserName].Value;
            var userName = !string.IsNullOrWhiteSpace(user.FullName) ? user.FullName : defaultUserName;

            await _emailService.SendOtpEmailAsync(
                user.Email!,
                userName,
                subject,
                message,
                code,
                expiryMinutes,
                cancellationToken);
        }

        private async Task<List<UploadedFile>> UploadCertificatesAsync(
            List<IFormFile> files,
            CancellationToken cancellationToken)
        {
            var uploadedFiles = new List<UploadedFile>();

            if (files is null)
            {
                return uploadedFiles;
            }

            foreach (var file in files)
            {
                var (uploaded, result) = await _fileValidator.UploadFile(
                    file, CertificateFilePlace, cancellationToken);
                if (!uploaded)
                {
                    await CleanupFilesAsync(uploadedFiles);
                    throw new ServiceUnavailableException(LocalizationKeys.Attachments.StorageUnavailable);
                }

                uploadedFiles.Add(new UploadedFile(
                    result,
                    Path.GetFileName(file.FileName),
                    InstructorCertificateType.Certificate,
                    CertificateFilePlace));
            }

            return uploadedFiles;
        }

        private async Task<List<UploadedFile>> UploadIntroVideoAsync(
            IFormFile? introVideo,
            CancellationToken cancellationToken)
        {
            var uploadedFiles = new List<UploadedFile>();

            if (introVideo is null || introVideo.Length == 0)
            {
                return uploadedFiles;
            }

            var (uploaded, result) = await _videoValidator.UploadVideo(
                introVideo, IntroVideoFilePlace, cancellationToken);
            if (!uploaded)
            {
                await CleanupFilesAsync(uploadedFiles);
                throw new ServiceUnavailableException(LocalizationKeys.Attachments.StorageUnavailable);
            }

            uploadedFiles.Add(new UploadedFile(
                result,
                Path.GetFileName(introVideo.FileName),
                InstructorCertificateType.IntroVideo,
                IntroVideoFilePlace));

            return uploadedFiles;
        }

        private async Task CleanupFilesAsync(IEnumerable<UploadedFile> files)
        {
            foreach (var file in files)
            {
                if (file.Place == IntroVideoFilePlace)
                {
                    await _videoValidator.DeleteVideo(file.Path, file.Place);
                }
                else
                {
                    await _fileValidator.DeleteFile(file.Path, file.Place);
                }
            }
        }

        private async Task DeleteUserAsync(ApplicationUser user)
        {
            try
            {
                await _userManager.DeleteAsync(user);
            }
            catch
            {
            }
        }

        private Result<RegisterResponseDto> BuildIdentityFailure(IdentityResult identityResult)
        {
            var errors = identityResult.Errors
                .Select(error => error.Description)
                .Where(description => !string.IsNullOrWhiteSpace(description))
                .ToArray();

            return Result<RegisterResponseDto>.Failure(
                _localizer[LocalizationKeys.ExceptionMessages.BadRequest].Value,
                StatusCodes.Status400BadRequest,
                errors);
        }

        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private sealed record UploadedFile(string Path, string OriginalFileName, InstructorCertificateType Type, int Place);
    }
}
