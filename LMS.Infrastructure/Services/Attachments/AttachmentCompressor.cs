using LMS.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO.Compression;
using System.Runtime.InteropServices;
using Windows.Media.MediaProperties;
using Windows.Media.Transcoding;
using Windows.Storage;

namespace LMS.Infrastructure.Services.Attachments
{
    public class AttachmentCompressor : IAttachmentCompressor
    {
        private const int ImageMaxDimension = 2560;
        private const long ImageMaxPixels = 16_000_000;
        private const int ImageJpegQuality = 82;
        private const int MaxExifBytes = 64 * 1024;

        private const long ImageMinBytes = 60 * 1024;
        private const long ArchiveMinBytes = 32 * 1024;
        private const long AudioMinBytes = 512 * 1024;
        private const long VideoMinBytes = 2 * 1024 * 1024;

        private const long SharedHostMemoryCap = 256L * 1024 * 1024;
        private const long ImageMemoryCeiling = SharedHostMemoryCap * 3 / 4;
        private const long MediaMemoryCeiling = SharedHostMemoryCap * 5 / 8;

        private const int VideoBitrate = 1_500_000;
        private const int AudioBitrate = 128_000;
        private const int VideoAudioBitrate = 96_000;

        private static readonly HashSet<string> ImageExtensions = new(StringComparer.OrdinalIgnoreCase)
            { ".jpg", ".jpeg", ".png", ".bmp" };

        private static readonly HashSet<string> ArchiveExtensions = new(StringComparer.OrdinalIgnoreCase)
            { ".docx", ".xlsx", ".zip" };

        private static readonly HashSet<string> AudioExtensions = new(StringComparer.OrdinalIgnoreCase)
            { ".wav" };

        private static readonly HashSet<string> VideoExtensions = new(StringComparer.OrdinalIgnoreCase)
            { ".mp4", ".avi", ".mkv", ".mov", ".wmv" };

        // 0 = untested, 1 = working, 2 = unavailable on this machine. Media Foundation is an
        // optional Windows Server feature, so a single activation failure disables retries.
        private static int _mediaFoundationState;

        private static readonly TimeSpan VideoTimeout = TimeSpan.FromMinutes(3);
        private static readonly TimeSpan AudioTimeout = TimeSpan.FromMinutes(2);

        private readonly IBaseFileService _baseFileService;
        private readonly ILogger<AttachmentCompressor> _logger;

        public AttachmentCompressor(
            IBaseFileService baseFileService,
            ILogger<AttachmentCompressor> logger)
        {
            _baseFileService = baseFileService;
            _logger = logger;
        }

        public async Task<string> CompressImageAsync(string relativePath, CancellationToken cancellationToken = default)
        {
            string? tempPath = null;
            try
            {
                var physicalPath = _baseFileService.GetPhysicalPath(relativePath);
                if (string.IsNullOrWhiteSpace(physicalPath) || !File.Exists(physicalPath))
                    return relativePath;

                var extension = Path.GetExtension(physicalPath);
                if (!ImageExtensions.Contains(extension))
                    return relativePath;

                var sourceLength = new FileInfo(physicalPath).Length;
                if (sourceLength < ImageMinBytes || IsMemoryHigh(ImageMemoryCeiling))
                    return relativePath;

                var targetExtension = extension.Equals(".bmp", StringComparison.OrdinalIgnoreCase) ? ".png" : extension;
                var jpegTarget = targetExtension.Equals(".jpg", StringComparison.OrdinalIgnoreCase) ||
                                 targetExtension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase);

                var folder = Path.GetDirectoryName(physicalPath)!;
                var newName = $"{Guid.NewGuid():N}{targetExtension}";
                tempPath = Path.Combine(folder, $"{newName}.tmp");

                using (var source = Image.FromFile(physicalPath))
                {
                    if (source.Width <= 0 || source.Height <= 0 ||
                        (long)source.Width * source.Height > ImageMaxPixels)
                        return relativePath;

                    if (source.Width > ImageMaxDimension || source.Height > ImageMaxDimension)
                    {
                        var scale = Math.Min(
                            (double)ImageMaxDimension / source.Width,
                            (double)ImageMaxDimension / source.Height);
                        var targetWidth = Math.Max(1, (int)Math.Round(source.Width * scale));
                        var targetHeight = Math.Max(1, (int)Math.Round(source.Height * scale));

                        using var resized = new Bitmap(
                            targetWidth, targetHeight,
                            jpegTarget ? PixelFormat.Format24bppRgb : PixelFormat.Format32bppArgb);

                        using (var graphics = Graphics.FromImage(resized))
                        using (var attributes = new ImageAttributes())
                        {
                            graphics.CompositingMode = CompositingMode.SourceCopy;
                            graphics.CompositingQuality = CompositingQuality.HighQuality;
                            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                            graphics.SmoothingMode = SmoothingMode.HighQuality;
                            attributes.SetWrapMode(WrapMode.TileFlipXY);
                            graphics.DrawImage(
                                source,
                                new Rectangle(0, 0, targetWidth, targetHeight),
                                0, 0, source.Width, source.Height,
                                GraphicsUnit.Pixel,
                                attributes);
                        }

                        SaveImage(resized, tempPath, jpegTarget);
                    }
                    else
                    {
                        SaveImage(source, tempPath, jpegTarget);
                    }
                }

                if (jpegTarget)
                    ApplyExifApp1(physicalPath, tempPath);

                if (new FileInfo(tempPath).Length >= sourceLength)
                {
                    TryDelete(tempPath);
                    return relativePath;
                }

                if (targetExtension.Equals(extension, StringComparison.OrdinalIgnoreCase))
                {
                    File.Move(tempPath, physicalPath, overwrite: true);
                    tempPath = null;
                    return relativePath;
                }

                File.Move(tempPath, Path.Combine(folder, newName));
                tempPath = null;
                File.Delete(physicalPath);

                var relativeFolder = Path.GetDirectoryName(relativePath.Replace('\\', '/'));
                return string.IsNullOrWhiteSpace(relativeFolder) ? newName : $"{relativeFolder}/{newName}";
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                TryDelete(tempPath);
                throw;
            }
            catch (Exception ex)
            {
                TryDelete(tempPath);
                _logger.LogWarning(ex, "Image compression skipped: {Message}", ex.Message);
                return relativePath;
            }
        }

        public async Task<string> CompressDocumentAsync(string relativePath, CancellationToken cancellationToken = default)
        {
            string? tempPath = null;
            try
            {
                var physicalPath = _baseFileService.GetPhysicalPath(relativePath);
                if (string.IsNullOrWhiteSpace(physicalPath) || !File.Exists(physicalPath))
                    return relativePath;

                if (!ArchiveExtensions.Contains(Path.GetExtension(physicalPath)))
                    return relativePath;

                var sourceLength = new FileInfo(physicalPath).Length;
                if (sourceLength < ArchiveMinBytes)
                    return relativePath;

                tempPath = Path.Combine(
                    Path.GetDirectoryName(physicalPath)!,
                    $"{Guid.NewGuid():N}{Path.GetExtension(physicalPath)}.tmp");

                using (var source = ZipFile.OpenRead(physicalPath))
                using (var destinationStream = new FileStream(
                    tempPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920,
                    FileOptions.Asynchronous | FileOptions.SequentialScan))
                using (var destination = new ZipArchive(destinationStream, ZipArchiveMode.Create))
                {
                    foreach (var entry in source.Entries)
                    {
                        var created = destination.CreateEntry(entry.FullName, CompressionLevel.SmallestSize);
                        created.LastWriteTime = entry.LastWriteTime;

                        if (entry.FullName.EndsWith("/", StringComparison.Ordinal) || entry.Length == 0)
                            continue;

                        await using var entrySource = entry.Open();
                        await using var entryDestination = created.Open();
                        await entrySource.CopyToAsync(entryDestination, 81920, cancellationToken);
                    }

                    await destinationStream.FlushAsync(cancellationToken);
                }

                if (new FileInfo(tempPath).Length >= sourceLength)
                {
                    TryDelete(tempPath);
                    return relativePath;
                }

                File.Move(tempPath, physicalPath, overwrite: true);
                tempPath = null;
                return relativePath;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                TryDelete(tempPath);
                throw;
            }
            catch (Exception ex)
            {
                TryDelete(tempPath);
                _logger.LogWarning(ex, "Document compression skipped: {Message}", ex.Message);
                return relativePath;
            }
        }

        public Task<string> CompressAudioAsync(string relativePath, CancellationToken cancellationToken = default)
            => CompressMediaAsync(relativePath, isVideo: false, cancellationToken);

        public Task<string> CompressVideoAsync(string relativePath, CancellationToken cancellationToken = default)
            => CompressMediaAsync(relativePath, isVideo: true, cancellationToken);

        private async Task<string> CompressMediaAsync(string relativePath, bool isVideo, CancellationToken cancellationToken)
        {
            string? outputPath = null;
            try
            {
                var physicalPath = _baseFileService.GetPhysicalPath(relativePath);
                if (string.IsNullOrWhiteSpace(physicalPath) || !File.Exists(physicalPath))
                    return relativePath;

                var extension = Path.GetExtension(physicalPath);
                if (isVideo ? !VideoExtensions.Contains(extension) : !AudioExtensions.Contains(extension))
                    return relativePath;

                var sourceLength = new FileInfo(physicalPath).Length;
                if (sourceLength < (isVideo ? VideoMinBytes : AudioMinBytes))
                    return relativePath;

                if (Volatile.Read(ref _mediaFoundationState) == 2 || IsMemoryHigh(MediaMemoryCeiling))
                    return relativePath;

                var folder = Path.GetDirectoryName(physicalPath)!;
                var targetExtension = isVideo ? ".mp4" : ".m4a";
                outputPath = Path.Combine(folder, $"{Guid.NewGuid():N}{targetExtension}");

                var sourceFile = await StorageFile.GetFileFromPathAsync(physicalPath).AsTask(cancellationToken);
                var outputFolder = await StorageFolder.GetFolderFromPathAsync(folder).AsTask(cancellationToken);
                var outputFile = await outputFolder
                    .CreateFileAsync(Path.GetFileName(outputPath), CreationCollisionOption.FailIfExists)
                    .AsTask(cancellationToken);
                outputPath = outputFile.Path;

                var profile = isVideo ? CreateVideoProfile() : CreateAudioProfile();
                var prepared = await new MediaTranscoder()
                    .PrepareFileTranscodeAsync(sourceFile, outputFile, profile)
                    .AsTask(cancellationToken);

                if (!prepared.CanTranscode)
                {
                    TryDelete(outputPath);
                    return relativePath;
                }

                Volatile.Write(ref _mediaFoundationState, 1);

                using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                timeout.CancelAfter(isVideo ? VideoTimeout : AudioTimeout);

                var operation = prepared.TranscodeAsync();
                using var registration = timeout.Token.Register(() =>
                {
                    try { operation.Cancel(); } catch { }
                });
                await operation.AsTask(timeout.Token);

                if (!File.Exists(outputPath) || new FileInfo(outputPath).Length >= sourceLength)
                {
                    TryDelete(outputPath);
                    return relativePath;
                }

                if (targetExtension.Equals(extension, StringComparison.OrdinalIgnoreCase))
                {
                    File.Move(outputPath, physicalPath, overwrite: true);
                    outputPath = null;
                    return relativePath;
                }

                File.Delete(physicalPath);
                var newName = Path.GetFileName(outputPath);
                outputPath = null;

                var relativeFolder = Path.GetDirectoryName(relativePath.Replace('\\', '/'));
                return string.IsNullOrWhiteSpace(relativeFolder) ? newName : $"{relativeFolder}/{newName}";
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                TryDelete(outputPath);
                throw;
            }
            catch (Exception ex) when (IsMediaFoundationMissing(ex))
            {
                Volatile.Write(ref _mediaFoundationState, 2);
                TryDelete(outputPath);
                _logger.LogWarning("Media compression disabled on this host: Windows Media Foundation is not available ({Message}).", ex.Message);
                return relativePath;
            }
            catch (Exception ex)
            {
                TryDelete(outputPath);
                _logger.LogWarning(ex, "Media compression skipped: {Message}", ex.Message);
                return relativePath;
            }
        }

        private static MediaEncodingProfile CreateVideoProfile()
        {
            var profile = MediaEncodingProfile.CreateMp4(VideoEncodingQuality.HD720p);
            profile.Video.Bitrate = VideoBitrate;
            profile.Video.FrameRate.Numerator = 30;
            profile.Video.FrameRate.Denominator = 1;
            profile.Audio.Bitrate = VideoAudioBitrate;
            return profile;
        }

        private static MediaEncodingProfile CreateAudioProfile()
        {
            var profile = MediaEncodingProfile.CreateM4a(AudioEncodingQuality.High);
            profile.Audio.Bitrate = AudioBitrate;
            return profile;
        }

        private static void SaveImage(Image image, string path, bool jpeg)
        {
            if (!jpeg)
            {
                image.Save(path, ImageFormat.Png);
                return;
            }

            var encoder = ImageCodecInfo.GetImageEncoders()
                .FirstOrDefault(codec => codec.FormatID == ImageFormat.Jpeg.Guid)
                ?? throw new InvalidOperationException("JPEG encoder is not available.");

            using var parameters = new EncoderParameters(1);
            parameters.Param[0] = new EncoderParameter(
                System.Drawing.Imaging.Encoder.Quality, (long)ImageJpegQuality);
            image.Save(path, encoder, parameters);
        }

        private static void ApplyExifApp1(string sourcePath, string targetPath)
        {
            if (!TryReadExifApp1(sourcePath, out var exif))
                return;

            var payload = File.ReadAllBytes(targetPath);
            if (payload.Length <= 2)
                return;

            var combinedPath = targetPath + ".exif";
            try
            {
                using (var destination = new FileStream(
                    combinedPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920,
                    FileOptions.SequentialScan))
                {
                    destination.Write(new byte[] { 0xFF, 0xD8 });
                    destination.Write(exif);
                    destination.Write(payload, 2, payload.Length - 2);
                    destination.Flush();
                }

                File.Delete(targetPath);
                File.Move(combinedPath, targetPath);
            }
            catch
            {
                TryDelete(combinedPath);
            }
        }

        private static bool TryReadExifApp1(string path, out byte[] segment)
        {
            segment = Array.Empty<byte>();
            try
            {
                using var stream = new FileStream(
                    path, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, FileOptions.SequentialScan);

                if (stream.ReadByte() != 0xFF || stream.ReadByte() != 0xD8)
                    return false;

                Span<byte> lengthBytes = stackalloc byte[2];
                while (true)
                {
                    if (stream.ReadByte() != 0xFF)
                        return false;

                    int marker = stream.ReadByte();
                    while (marker == 0xFF)
                        marker = stream.ReadByte();

                    if (marker < 0)
                        return false;

                    if (marker == 0x01 || (marker >= 0xD0 && marker <= 0xD8))
                        continue;

                    if (marker == 0xD9 || marker == 0xDA)
                        return false;

                    stream.ReadExactly(lengthBytes);
                    var length = (lengthBytes[0] << 8) | lengthBytes[1];
                    if (length < 2)
                        return false;

                    if (marker == 0xE1 && length >= 8 && length + 2 <= MaxExifBytes)
                    {
                        var payload = new byte[length - 2];
                        stream.ReadExactly(payload);

                        if (payload[0] == (byte)'E' && payload[1] == (byte)'x' && payload[2] == (byte)'i' &&
                            payload[3] == (byte)'f' && payload[4] == 0 && payload[5] == 0)
                        {
                            segment = new byte[length + 2];
                            segment[0] = 0xFF;
                            segment[1] = 0xE1;
                            segment[2] = lengthBytes[0];
                            segment[3] = lengthBytes[1];
                            payload.CopyTo(segment.AsSpan(4));
                            return true;
                        }

                        continue;
                    }

                    stream.Seek(length - 2, SeekOrigin.Current);
                }
            }
            catch
            {
                return false;
            }
        }

        private static bool IsMediaFoundationMissing(Exception ex)
        {
            // Only activation-level failures mean the host lacks Media Foundation; input-specific
            // codec errors (unsupported file) must not disable media compression permanently.
            if (ex is TypeLoadException or DllNotFoundException or PlatformNotSupportedException or EntryPointNotFoundException)
                return true;

            return ex is COMException com &&
                   (com.HResult == unchecked((int)0x80040154) || com.HResult == unchecked((int)0x80040111));
        }

        private static bool IsMemoryHigh(long ceilingBytes)
            => Process.GetCurrentProcess().PrivateMemorySize64 > ceilingBytes;

        private static void TryDelete(string? path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return;

            try
            {
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch
            {
            }
        }
    }
}
