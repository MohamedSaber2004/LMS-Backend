namespace LMS.Domain.Entities
{
    public class PolicySection
    {
        public string Title { get; private set; } = string.Empty;

        public string Body { get; private set; } = string.Empty;

        private PolicySection() { }

        public PolicySection(string title, string body)
        {
            Title = title;
            Body = body;
        }
    }
}
