using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Common.Services;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using System.Buffers;
using System.Text.Json;

namespace LMS.Infrastructure.Services.Attachments
{
    public class ChunkedUploadStorage : IChunkedUploadStorage
    {
        private const string MetaFileName = "meta.json";
        private const int CopyBufferSize = 1024 * 1024;

        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<ChunkedUploadStorage> _logger;

        public ChunkedUploadStorage(
            IWebHostEnvironment environment,
            ILogger<ChunkedUploadStorage> logger)
        {
            _environment = environment;
            _logger = logger;
        }

        private string RootPath => Path.Combine(_environment.ContentRootPath, "App_Data", "ChunkedUploads");

        public async Task<ChunkedUploadSession> CreateSessionAsync(
            string fileName,
            long totalSize,
            MediaKind mediaType,
            int place,
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            var uploadId = Guid.NewGuid();
            var sessionPath = GetSessionPath(uploadId);
            Directory.CreateDirectory(sessionPath);

            var meta = new ChunkedUploadMeta
            {
                UploadId = uploadId,
                FileName = fileName,
                TotalSize = totalSize,
                TotalChunks = (int)Math.Ceiling(totalSize / (double)ChunkedUploadSettings.ChunkSizeBytes),
                MediaType = (int)mediaType,
                Place = place,
                UserId = userId,
                CreatedAtUtc = DateTimeOffset.UtcNow
            };

            await File.WriteAllTextAsync(
                Path.Combine(sessionPath, MetaFileName),
                JsonSerializer.Serialize(meta, JsonOptions),
                cancellationToken);

            CleanupExpiredSessions();

            return new ChunkedUploadSession(uploadId, ChunkedUploadSettings.ChunkSizeBytes, meta.TotalChunks);
        }

        public async Task<ChunkedUploadFailure> SaveChunkAsync(
            Guid uploadId,
            Guid userId,
            int index,
            long length,
            Stream content,
            CancellationToken cancellationToken = default)
        {
            var sessionPath = GetSessionPath(uploadId);
            var meta = await ReadMetaAsync(sessionPath);

            if (meta is null)
                return ChunkedUploadFailure.SessionNotFound;

            if (meta.UserId != userId)
                return ChunkedUploadFailure.Forbidden;

            if (index < 0 || index >= meta.TotalChunks)
                return ChunkedUploadFailure.InvalidChunkIndex;

            var expectedLength = GetChunkLength(meta, index);
            if (length != expectedLength)
                return ChunkedUploadFailure.ChunkSizeMismatch;

            var tempPath = Path.Combine(sessionPath, $"{index}.part.tmp");
            var finalPath = Path.Combine(sessionPath, $"{index}.part");

            try
            {
                var written = 0L;
                await using (var destination = new FileStream(
                    tempPath, FileMode.Create, FileAccess.Write, FileShare.None, 81920,
                    FileOptions.Asynchronous | FileOptions.SequentialScan))
                {
                    var buffer = ArrayPool<byte>.Shared.Rent(81920);
                    try
                    {
                        int read;
                        while (written <= expectedLength &&
                               (read = await content.ReadAsync(buffer.AsMemory(0, 81920), cancellationToken)) > 0)
                        {
                            written += read;
                            if (written > expectedLength)
                                break;

                            await destination.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
                        }

                        await destination.FlushAsync(cancellationToken);
                    }
                    finally
                    {
                        ArrayPool<byte>.Shared.Return(buffer);
                    }
                }

                if (written != expectedLength)
                {
                    TryDelete(tempPath);
                    return ChunkedUploadFailure.ChunkSizeMismatch;
                }

                File.Move(tempPath, finalPath, overwrite: true);
                return ChunkedUploadFailure.None;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                TryDelete(tempPath);
                throw;
            }
            catch (Exception ex)
            {
                TryDelete(tempPath);
                _logger.LogWarning(ex, "Saving chunk {Index} for upload {UploadId} failed.", index, uploadId);
                return ChunkedUploadFailure.StorageFailure;
            }
        }

        public async Task<(ChunkedUploadFailure Failure, ChunkedUploadSource? Source)> MergeAsync(
            Guid uploadId,
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            var sessionPath = GetSessionPath(uploadId);
            var meta = await ReadMetaAsync(sessionPath);

            if (meta is null)
                return (ChunkedUploadFailure.SessionNotFound, null);

            if (meta.UserId != userId)
                return (ChunkedUploadFailure.Forbidden, null);

            var mergedLength = 0L;
            for (var index = 0; index < meta.TotalChunks; index++)
            {
                var chunk = new FileInfo(Path.Combine(sessionPath, $"{index}.part"));
                if (!chunk.Exists || chunk.Length != GetChunkLength(meta, index))
                    return (ChunkedUploadFailure.UploadIncomplete, null);

                mergedLength += chunk.Length;
            }

            if (mergedLength != meta.TotalSize)
                return (ChunkedUploadFailure.UploadIncomplete, null);

            var mergedPath = Path.Combine(sessionPath, $"merged{Path.GetExtension(meta.FileName)}");

            try
            {
                await using (var destination = new FileStream(
                    mergedPath, FileMode.Create, FileAccess.Write, FileShare.None, CopyBufferSize,
                    FileOptions.Asynchronous | FileOptions.SequentialScan))
                {
                    var buffer = ArrayPool<byte>.Shared.Rent(CopyBufferSize);
                    try
                    {
                        for (var index = 0; index < meta.TotalChunks; index++)
                        {
                            await using var chunk = new FileStream(
                                Path.Combine(sessionPath, $"{index}.part"),
                                FileMode.Open, FileAccess.Read, FileShare.Read, CopyBufferSize,
                                FileOptions.Asynchronous | FileOptions.SequentialScan);

                            int read;
                            while ((read = await chunk.ReadAsync(buffer.AsMemory(0, CopyBufferSize), cancellationToken)) > 0)
                            {
                                await destination.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
                            }
                        }

                        await destination.FlushAsync(cancellationToken);
                    }
                    finally
                    {
                        ArrayPool<byte>.Shared.Return(buffer);
                    }
                }

                if (new FileInfo(mergedPath).Length != meta.TotalSize)
                {
                    TryDelete(mergedPath);
                    return (ChunkedUploadFailure.UploadIncomplete, null);
                }

                var source = new ChunkedUploadSource(
                    mergedPath, meta.FileName, (MediaKind)meta.MediaType, meta.Place);

                return (ChunkedUploadFailure.None, source);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                TryDelete(mergedPath);
                throw;
            }
            catch (Exception ex)
            {
                TryDelete(mergedPath);
                _logger.LogWarning(ex, "Merging chunks for upload {UploadId} failed.", uploadId);
                return (ChunkedUploadFailure.StorageFailure, null);
            }
        }

        public async Task<ChunkedUploadFailure> AbortAsync(Guid uploadId, Guid userId)
        {
            var sessionPath = GetSessionPath(uploadId);
            var meta = await ReadMetaAsync(sessionPath);

            if (meta is null)
                return ChunkedUploadFailure.SessionNotFound;

            if (meta.UserId != userId)
                return ChunkedUploadFailure.Forbidden;

            DeleteSession(uploadId);
            return ChunkedUploadFailure.None;
        }

        public Task DeleteSessionAsync(Guid uploadId)
        {
            DeleteSession(uploadId);
            return Task.CompletedTask;
        }

        private static long GetChunkLength(ChunkedUploadMeta meta, int index)
        {
            return index < meta.TotalChunks - 1
                ? ChunkedUploadSettings.ChunkSizeBytes
                : meta.TotalSize - (long)ChunkedUploadSettings.ChunkSizeBytes * (meta.TotalChunks - 1);
        }

        private string GetSessionPath(Guid uploadId)
            => Path.Combine(RootPath, uploadId.ToString("N"));

        private static async Task<ChunkedUploadMeta?> ReadMetaAsync(string sessionPath)
        {
            var metaPath = Path.Combine(sessionPath, MetaFileName);
            if (!File.Exists(metaPath))
                return null;

            try
            {
                var json = await File.ReadAllTextAsync(metaPath);
                return JsonSerializer.Deserialize<ChunkedUploadMeta>(json, JsonOptions);
            }
            catch
            {
                return null;
            }
        }

        private void DeleteSession(Guid uploadId)
        {
            try
            {
                var sessionPath = GetSessionPath(uploadId);
                if (Directory.Exists(sessionPath))
                    Directory.Delete(sessionPath, recursive: true);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Deleting chunked upload session {UploadId} failed.", uploadId);
            }
        }

        private void CleanupExpiredSessions()
        {
            try
            {
                if (!Directory.Exists(RootPath))
                    return;

                var cutoff = DateTime.UtcNow - ChunkedUploadSettings.SessionLifetime;

                foreach (var directory in Directory.EnumerateDirectories(RootPath))
                {
                    if (new DirectoryInfo(directory).LastWriteTimeUtc >= cutoff)
                        continue;

                    try
                    {
                        Directory.Delete(directory, recursive: true);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Deleting expired chunked upload session {Directory} failed.", directory);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Cleaning expired chunked upload sessions failed.");
            }

        }

        private static void TryDelete(string path)
        {
            try
            {
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch
            {
            }
        }

        private sealed class ChunkedUploadMeta
        {
            public Guid UploadId { get; set; }
            public string FileName { get; set; } = string.Empty;
            public long TotalSize { get; set; }
            public int TotalChunks { get; set; }
            public int MediaType { get; set; }
            public int Place { get; set; }
            public Guid UserId { get; set; }
            public DateTimeOffset CreatedAtUtc { get; set; }
        }
    }
}
