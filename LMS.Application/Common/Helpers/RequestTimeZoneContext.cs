using Microsoft.AspNetCore.Http;

namespace LMS.Application.Common.Helpers
{
    public static class RequestTimeZoneContext
    {
        public const string RequestHeaderName = "X-TimeZone-Id";
        public const string ResponseHeaderName = "timezoneid";

        private static readonly string[] RequestHeaderNames = { RequestHeaderName, ResponseHeaderName };
        private static readonly string[] RequestQueryKeys = { "timeZoneId", "timezoneid" };
        private static readonly AsyncLocal<TimeZoneInfo?> Zone = new();

        public static TimeZoneInfo? Current
        {
            get => Zone.Value;
            set => Zone.Value = value;
        }

        public static TimeZoneInfo? Resolve(HttpRequest? request)
        {
            if (request is null)
            {
                return null;
            }

            foreach (var headerName in RequestHeaderNames)
            {
                if (TimezoneHelper.TryResolve(request.Headers[headerName].FirstOrDefault(), out var zone)
                    && zone is not null)
                {
                    return zone;
                }
            }

            foreach (var queryKey in RequestQueryKeys)
            {
                if (TimezoneHelper.TryResolve(request.Query[queryKey].FirstOrDefault(), out var zone)
                    && zone is not null)
                {
                    return zone;
                }
            }

            return null;
        }
    }
}
