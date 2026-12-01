using LMS.Application.Common.Interfaces;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Common.Helpers
{
    internal static class FcmTokenHelper
    {
        public const int MaxTokenLength = 512;

        public static async Task UpsertAsync(
            ILmsDbContext context,
            Guid userId,
            string? rawToken,
            FcmPlatform? platform,
            string? deviceId,
            DateTime nowUtc,
            CancellationToken cancellationToken)
        {
            if (userId == Guid.Empty || string.IsNullOrWhiteSpace(rawToken))
            {
                return;
            }

            var token = rawToken.Trim();
            if (token.Length > MaxTokenLength)
            {
                token = token[..MaxTokenLength];
            }

            var existing = await context.UserFcmTokens
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(t => t.Token == token, cancellationToken);

            if (existing is not null)
            {
                existing.ReassignOrTouch(userId, platform, deviceId, nowUtc);
                return;
            }

            await context.UserFcmTokens.AddAsync(
                UserFcmToken.Create(userId, token, platform, deviceId, nowUtc),
                cancellationToken);
        }

        public static async Task DeactivateAsync(
            ILmsDbContext context,
            Guid userId,
            string? rawToken,
            CancellationToken cancellationToken)
        {
            if (userId == Guid.Empty || string.IsNullOrWhiteSpace(rawToken))
            {
                return;
            }

            var token = rawToken.Trim();
            var existing = await context.UserFcmTokens
                .FirstOrDefaultAsync(t => t.UserId == userId && t.Token == token, cancellationToken);

            existing?.MarkAsDeleted(userId.ToString());
        }
    }
}
