using LMS.API.Services;
using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace LMS.API.Middlewares
{
    public class RequestTimeZoneMiddleware
    {
        public const string ResponseHeaderName = RequestTimeZoneContext.ResponseHeaderName;
        public const string RequestHeaderName = RequestTimeZoneContext.RequestHeaderName;
        public const string DefaultTimeZoneId = "Africa/Cairo";

        private const string UserCacheKeyPrefix = "request-timezone:user:";
        private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);
        private static readonly string[] IgnoredPathPrefixes = { "/swagger", "/net-tracker", "/files", "/health" };

        private static readonly Lazy<TimeZoneInfo> FallbackZone = new(() =>
            TimezoneHelper.TryResolve(DefaultTimeZoneId, out var zone) && zone is not null
                ? zone
                : TimeZoneInfo.Utc);

        private readonly RequestDelegate _next;
        private readonly IMemoryCache _cache;
        private readonly ILogger<RequestTimeZoneMiddleware> _logger;

        public RequestTimeZoneMiddleware(
            RequestDelegate next,
            IMemoryCache cache,
            ILogger<RequestTimeZoneMiddleware> logger)
        {
            _next = next;
            _cache = cache;
            _logger = logger;
        }

        public async Task InvokeAsync(
            HttpContext context,
            ILmsDbContext dbContext,
            ICurrentUserService currentUserService)
        {
            if (HttpMethods.IsOptions(context.Request.Method) || ShouldSkip(context.Request.Path))
            {
                await _next(context);
                return;
            }

            var zone = RequestTimeZoneContext.Resolve(context.Request);
            if (zone is null)
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsJsonAsync(new
                {
                    message = $"A valid IANA time zone is required in the '{RequestHeaderName}' header (or '{ResponseHeaderName}')."
                });
                return;
            }

            RequestTimeZoneContext.Current = zone;
            context.Response.Headers[ResponseHeaderName] = zone.Id;

            try
            {
                await _next(context);
            }
            finally
            {
                RequestTimeZoneContext.Current = null;
            }
        }

        private async Task<TimeZoneInfo> ResolveZoneAsync(
            HttpContext context,
            ILmsDbContext dbContext,
            ICurrentUserService currentUserService)
        {
            var requestedZone = RequestTimeZoneContext.Resolve(context.Request);
            if (requestedZone is not null)
            {
                return requestedZone;
            }

            if (!currentUserService.IsAuthenticated || currentUserService.UserId == Guid.Empty)
            {
                return FallbackZone.Value;
            }

            var cacheKey = UserCacheKeyPrefix + currentUserService.UserId;
            if (_cache.TryGetValue(cacheKey, out string? cachedZoneId)
                && TimezoneHelper.TryResolve(cachedZoneId, out var cachedZone)
                && cachedZone is not null)
            {
                return cachedZone;
            }

            try
            {
                var anchor = await dbContext.ApplicationUsers.AsNoTracking()
                    .Where(user => user.Id == currentUserService.UserId)
                    .Select(user => new { user.CountryId, user.PhoneNumber })
                    .FirstOrDefaultAsync(context.RequestAborted);

                var resolvedZoneId = anchor is null
                    ? null
                    : await CountryTimezoneResolver.ResolveAsync(
                        dbContext, anchor.CountryId, anchor.PhoneNumber, context.RequestAborted);

                if (TimezoneHelper.TryResolve(resolvedZoneId, out var zone) && zone is not null)
                {
                    _cache.Set(cacheKey, zone.Id, CacheDuration);
                    return zone;
                }
            }
            catch (Exception ex) when (!context.RequestAborted.IsCancellationRequested)
            {
                _logger.LogWarning(ex, "Could not resolve the caller's time zone; falling back to {TimeZoneId}.", FallbackZone.Value.Id);
            }

            _cache.Set(cacheKey, FallbackZone.Value.Id, CacheDuration);
            return FallbackZone.Value;
        }

        private static bool ShouldSkip(PathString path)
            => IgnoredPathPrefixes.Any(prefix => path.StartsWithSegments(prefix, StringComparison.OrdinalIgnoreCase));
    }
}
