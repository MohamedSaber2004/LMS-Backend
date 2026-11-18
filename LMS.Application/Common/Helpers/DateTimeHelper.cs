using System.Globalization;

namespace LMS.Application.Common.Helpers
{
    public static class DateTimeHelper
    {
        public const string OutputFormat = "yyyy-MM-dd'T'HH:mm:ss'Z'";

        public const string LocalOutputFormat = "yyyy-MM-dd'T'HH:mm:sszzz";

        public static DateTime EnsureUtc(DateTime value) => value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Unspecified => DateTime.SpecifyKind(value, DateTimeKind.Utc),
            _ => value.ToUniversalTime()
        };

        public static string FormatUtc(DateTime value)
            => EnsureUtc(value).ToString(OutputFormat, CultureInfo.InvariantCulture);

        public static string? FormatUtc(DateTime? value)
            => value.HasValue ? FormatUtc(value.Value) : null;

        public static string Format(DateTime value, TimeZoneInfo? zone)
        {
            var utc = EnsureUtc(value);

            if (zone is null)
            {
                return utc.ToString(OutputFormat, CultureInfo.InvariantCulture);
            }

            var offset = zone.GetUtcOffset(utc);
            if (offset == TimeSpan.Zero)
            {
                return utc.ToString(OutputFormat, CultureInfo.InvariantCulture);
            }

            return new DateTimeOffset(utc).ToOffset(offset)
                .ToString(LocalOutputFormat, CultureInfo.InvariantCulture);
        }

        public static string? Format(DateTime? value, TimeZoneInfo? zone)
            => value.HasValue ? Format(value.Value, zone) : null;
    }
}
