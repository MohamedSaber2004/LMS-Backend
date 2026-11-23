using LMS.Application.Common.Services;
using LMS.Domain.Enums;

namespace LMS.Application.Features.Conversations.Commands.SendMessage
{
    internal static class ConversationAttachmentPath
    {
        public static bool TryNormalize(string? attachmentUrl, MediaKind mediaKind, out string storedPath)
        {
            storedPath = string.Empty;

            if (string.IsNullOrWhiteSpace(attachmentUrl))
            {
                return false;
            }

            var url = attachmentUrl.Trim();

            if (url.Contains("..", StringComparison.Ordinal)
                || url.Contains('\\')
                || url.Contains("://", StringComparison.Ordinal)
                || url.StartsWith('/'))
            {
                return false;
            }

            var folder = UploadPaths.GetPath((int)mediaKind)?.Trim('/');
            if (string.IsNullOrWhiteSpace(folder))
            {
                return false;
            }

            var separatorIndex = url.IndexOf('_');
            if (separatorIndex > 0 && int.TryParse(url.AsSpan(0, separatorIndex), out var place))
            {
                var fileName = url[(separatorIndex + 1)..];
                if (place != (int)mediaKind || string.IsNullOrWhiteSpace(fileName) || fileName.Contains('/'))
                {
                    return false;
                }

                storedPath = $"{folder}/{fileName}";
                return true;
            }

            if (url.StartsWith(folder + "/", StringComparison.OrdinalIgnoreCase))
            {
                storedPath = url;
                return true;
            }

            return false;
        }
    }
}
