using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class AiAgent : BaseEntity<Guid>
    {
        public string? SystemPrompt { get; private set; }

        public string? Model { get; private set; }

        public static AiAgent Create(string? systemPrompt, string? model)
        {
            return new AiAgent
            {
                SystemPrompt = systemPrompt,
                Model = model
            };
        }

        public void Update(string? systemPrompt, string? model)
        {
            SystemPrompt = systemPrompt;
            Model = model;
        }
    }
}
