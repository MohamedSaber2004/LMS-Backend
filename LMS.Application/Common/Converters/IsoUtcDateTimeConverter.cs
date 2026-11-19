using System.Text.Json;
using System.Text.Json.Serialization;
using LMS.Application.Common.Helpers;

namespace LMS.Application.Common.Converters
{
    public class IsoUtcDateTimeConverter : JsonConverter<DateTime>
    {
        public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String && reader.TryGetDateTime(out var date))
            {
                return DateTimeHelper.ParseRequest(date, RequestTimeZoneContext.Current);
            }
            return DateTimeHelper.ParseRequest(reader.GetDateTime(), RequestTimeZoneContext.Current);
        }

        public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
        {
            IsoDateTimeWriter.Write(writer, DateTimeHelper.Format(value, RequestTimeZoneContext.Current));
        }
    }


    public class IsoUtcNullableDateTimeConverter : JsonConverter<DateTime?>
    {
        public override DateTime? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
                return null;

            if (reader.TokenType == JsonTokenType.String && reader.TryGetDateTime(out var date))
            {
                return DateTimeHelper.ParseRequest(date, RequestTimeZoneContext.Current);
            }
            return DateTimeHelper.ParseRequest(reader.GetDateTime(), RequestTimeZoneContext.Current);
        }

        public override void Write(Utf8JsonWriter writer, DateTime? value, JsonSerializerOptions options)
        {
            if (!value.HasValue)
            {
                writer.WriteNullValue();
                return;
            }

            IsoDateTimeWriter.Write(writer, DateTimeHelper.Format(value.Value, RequestTimeZoneContext.Current));
        }
    }

    internal static class IsoDateTimeWriter
    {
        // The JSON encoder escapes '+' as \u002B, so the ISO string is written raw; its characters
        // come from a fixed DateTime format (digits, '-', ':', 'T', '.' and a sign) only.
        public static void Write(Utf8JsonWriter writer, string value)
            => writer.WriteRawValue($"\"{value}\"", skipInputValidation: true);
    }
}
