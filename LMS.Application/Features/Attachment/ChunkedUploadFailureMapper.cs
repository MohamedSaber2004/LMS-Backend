using LMS.Application.Common.Models;
using LMS.Application.Localization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Attachment
{
    internal static class ChunkedUploadFailureMapper
    {
        internal static Result<T> ToFailure<T>(
            this ChunkedUploadFailure failure,
            IStringLocalizer<Messages> localizer)
        {
            return failure switch
            {
                ChunkedUploadFailure.SessionNotFound => Result<T>.Failure(
                    localizer[LocalizationKeys.Attachments.ChunkedUploadNotFound].Value,
                    StatusCodes.Status404NotFound),
                ChunkedUploadFailure.Forbidden => Result<T>.Failure(
                    localizer[LocalizationKeys.Attachments.ChunkedUploadForbidden].Value,
                    StatusCodes.Status403Forbidden),
                ChunkedUploadFailure.InvalidChunkIndex => Result<T>.Failure(
                    localizer[LocalizationKeys.Attachments.ChunkIndexOutOfRange].Value,
                    StatusCodes.Status400BadRequest),
                ChunkedUploadFailure.ChunkSizeMismatch => Result<T>.Failure(
                    localizer[LocalizationKeys.Attachments.ChunkSizeMismatch].Value,
                    StatusCodes.Status400BadRequest),
                ChunkedUploadFailure.UploadIncomplete => Result<T>.Failure(
                    localizer[LocalizationKeys.Attachments.ChunkedUploadIncomplete].Value,
                    StatusCodes.Status400BadRequest),
                _ => Result<T>.Failure(
                    localizer[LocalizationKeys.Attachments.UploadFailed].Value,
                    StatusCodes.Status400BadRequest)
            };
        }
    }
}
