namespace LMS.Application.Common.Options
{
    public class FirebaseSettings
    {
        public const string SectionName = "Firebase";

        public bool Enabled { get; set; }
        public FirebaseWebSettings Web { get; set; } = new();
        public FirebaseAndroidSettings Android { get; set; } = new();
        public FirebaseIosSettings Ios { get; set; } = new();
    }

    public class FirebaseWebSettings
    {
        public string Urgency { get; set; } = "high";
        public string? Icon { get; set; }
        public string? Badge { get; set; }
        public string? Link { get; set; }
    }

    public class FirebaseAndroidSettings
    {
        public string Priority { get; set; } = "high";
        public string ChannelId { get; set; } = "default";
        public string? Icon { get; set; }
        public string Sound { get; set; } = "default";
        public int? TimeToLiveSeconds { get; set; } = 86400;
    }

    public class FirebaseIosSettings
    {
        public string Sound { get; set; } = "default";
        public int? Badge { get; set; } = 1;
        public bool ContentAvailable { get; set; } = true;
        public bool MutableContent { get; set; } = true;
    }
}
