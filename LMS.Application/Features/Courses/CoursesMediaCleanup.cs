using LMS.Application.Common.Interfaces;
using LMS.Domain.Enums;

namespace LMS.Application.Features.Courses
{
    internal static class CoursesMediaCleanup
    {
        internal const int CoverPlace = (int)MediaKind.Image;
        internal const int VideoPlace = (int)MediaKind.Video;
        internal const int StudyBookPlace = (int)MediaKind.Document;

        internal static async Task PurgeStoredFilesAsync(
            IVideoValidator videoValidator,
            IFileValidator fileValidator,
            IImageValidator imageValidator,
            IEnumerable<string?> tokens)
        {
            foreach (var token in tokens
                .Where(token => !string.IsNullOrWhiteSpace(token))
                .Select(token => token!)
                .Distinct())
            {
                if (token.StartsWith($"{VideoPlace}_", StringComparison.Ordinal))
                {
                    await videoValidator.DeleteVideo(token, VideoPlace);
                }
                else if (token.StartsWith($"{StudyBookPlace}_", StringComparison.Ordinal))
                {
                    await fileValidator.DeleteFile(token, StudyBookPlace);
                }
                else if (token.StartsWith($"{CoverPlace}_", StringComparison.Ordinal))
                {
                    await imageValidator.DeleteImage(token, CoverPlace);
                }
            }
        }
    }
}
