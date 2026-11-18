namespace LMS.Application.Common.Helpers
{
    public static class RequestTimeZoneContext
    {
        private static readonly AsyncLocal<TimeZoneInfo?> Zone = new();

        public static TimeZoneInfo? Current
        {
            get => Zone.Value;
            set => Zone.Value = value;
        }
    }
}
