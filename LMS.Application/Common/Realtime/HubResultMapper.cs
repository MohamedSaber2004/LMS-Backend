using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Localization;
using Microsoft.AspNetCore.Http;

namespace LMS.Application.Common.Realtime
{
    internal static class HubResultMapper
    {
        public static Result<T> ToResult<T>(Exception exception, string? culture)
        {
            switch (exception)
            {
                case FluentValidation.ValidationException validationException:
                {
                    var errors = validationException.Errors
                        .GroupBy(error => string.IsNullOrWhiteSpace(error.PropertyName)
                            ? Result.GeneralErrorsKey
                            : error.PropertyName)
                        .ToDictionary(
                            group => group.Key,
                            group => group.Select(error => Localize(error.ErrorMessage, culture)).ToArray());

                    return Result<T>.Failure(
                        errors,
                        Localize(LocalizationKeys.ExceptionMessages.Validation, culture),
                        StatusCodes.Status400BadRequest);
                }

                case ILocalizedException localizedException:
                {
                    var message = Localize(
                        localizedException.LocalizationKey,
                        culture,
                        localizedException.Args);

                    return Result<T>.Failure(
                        new Dictionary<string, string[]> { [Result.GeneralErrorsKey] = new[] { message } },
                        message,
                        localizedException.StatusCode);
                }

                case UnauthorizedAccessException:
                {
                    var message = Localize(LocalizationKeys.ExceptionMessages.Unauthorized, culture);
                    return Result<T>.Failure(
                        new Dictionary<string, string[]> { [Result.GeneralErrorsKey] = new[] { message } },
                        message,
                        StatusCodes.Status401Unauthorized);
                }

                default:
                {
                    var message = Localize(LocalizationKeys.ExceptionMessages.InternalServerError, culture);
                    return Result<T>.Failure(
                        new Dictionary<string, string[]> { [Result.GeneralErrorsKey] = new[] { message } },
                        message,
                        StatusCodes.Status500InternalServerError);
                }
            }
        }

        public static Result<T> Timeout<T>(string? culture)
        {
            var message = Localize(LocalizationKeys.ExceptionMessages.RequestTimeout, culture);
            return Result<T>.Failure(
                new Dictionary<string, string[]> { [Result.GeneralErrorsKey] = new[] { message } },
                message,
                StatusCodes.Status408RequestTimeout);
        }

        private static string Localize(string key, string? culture, params object[]? args)
        {
            return args is { Length: > 0 }
                ? JsonLocalizationProvider.GetLocalizedString(key, culture, args)
                : JsonLocalizationProvider.GetLocalizedString(key, culture);
        }
    }
}
