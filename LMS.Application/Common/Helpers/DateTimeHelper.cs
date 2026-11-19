using System.Globalization;

namespace LMS.Application.Common.Helpers
{
    public static class DateTimeHelper
    {
        public const string OutputFormat = "yyyy-MM-dd'T'HH:mm:ss'Z'";

        public const string LocalOutputFormat = "yyyy-MM-dd'T'HH:mm:ss";

        public static DateTime EnsureUtc(DateTime value) => value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Unspecified => DateTime.SpecifyKind(value, DateTimeKind.Utc),
            _ => value.ToUniversalTime()
        };

        public static DateTime ParseRequest(DateTime value, TimeZoneInfo? zone)
        {
            if (value.Kind != DateTimeKind.Unspecified || zone is null || zone.IsInvalidTime(value))
            {
                return EnsureUtc(value);
            }

            return TimeZoneInfo.ConvertTimeToUtc(value, zone);
        }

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

            return TimeZoneInfo.ConvertTimeFromUtc(utc, zone)
                .ToString(LocalOutputFormat, CultureInfo.InvariantCulture);
        }

        public static string? Format(DateTime? value, TimeZoneInfo? zone)
            => value.HasValue ? Format(value.Value, zone) : null;
    }
}
