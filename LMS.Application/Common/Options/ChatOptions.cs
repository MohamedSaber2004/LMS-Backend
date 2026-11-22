namespace LMS.Application.Common.Options
{
    public sealed class ChatOptions
    {
        public const string SectionName = "Chat";

        public int MaxMessageLength { get; set; } = 2000;
    }
}
