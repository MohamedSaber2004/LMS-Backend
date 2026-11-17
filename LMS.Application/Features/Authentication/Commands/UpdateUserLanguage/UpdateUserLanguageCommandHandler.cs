using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Extensions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Authentication.Commands.UpdateUserLanguage
{
    public class UpdateUserLanguageCommandHandler : IRequestHandler<UpdateUserLanguageCommand, Result<string>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public UpdateUserLanguageCommandHandler(
            UserManager<ApplicationUser> userManager,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _userManager = userManager;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<string>> Handle(UpdateUserLanguageCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(_currentUserService.UserId.ToString())
                ?? throw new UnAuthorizedException();

            user.SetLanguage(request.Language);

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                var errors = updateResult.Errors.Select(error => error.Description).ToArray();
                return Result<string>.Failure(
                    _localizer[LocalizationKeys.ExceptionMessages.BadRequest].Value,
                    StatusCodes.Status400BadRequest,
                    errors);
            }

            return Result<string>.Success(
                request.Language.ToCode(),
                _localizer[LocalizationKeys.Authentication.LanguageUpdatedSuccess].Value);
        }
    }
}
