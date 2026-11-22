using LMS.Domain.Enums;

namespace LMS.Application.Common.Services
{
    public static class ChunkedUploadSettings
    {
        public const int ChunkSizeBytes = 4 * 1024 * 1024;

        public const long MaxImageBytes = 20L * 1024 * 1024;
        public const long MaxVideoBytes = 1024L * 1024 * 1024;
        public const long MaxAudioBytes = 300L * 1024 * 1024;
        public const long MaxDocumentBytes = 100L * 1024 * 1024;

        public static readonly TimeSpan SessionLifetime = TimeSpan.FromHours(24);

        public static long GetMaxBytes(MediaKind mediaType)
        {
            return mediaType switch
            {
                MediaKind.Image => MaxImageBytes,
                MediaKind.Video => MaxVideoBytes,
                MediaKind.Audio => MaxAudioBytes,
                MediaKind.Document => MaxDocumentBytes,
                _ => 0
            };
        }
    }
}
