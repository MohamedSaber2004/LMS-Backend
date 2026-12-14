using LMS.Domain.Common;
using LMS.Domain.Enums;

namespace LMS.Domain.Entities
{
    public class LiveRoomChatMessage : BaseEntity<Guid>
    {
        public Guid LiveRoomId { get; private set; }
        public virtual LiveRoom LiveRoom { get; private set; } = null!;

        public Guid SenderId { get; private set; }
        public string SenderName { get; private set; } = null!;

        public string? Message { get; private set; }
        public MediaKind? MediaType { get; private set; }
        public string? FileName { get; private set; }

        public DateTime SentAtUtc { get; private set; }

        private LiveRoomChatMessage() { }

        public static LiveRoomChatMessage Create(
            Guid liveRoomId,
            Guid senderId,
            string senderName,
            string? message,
            MediaKind? mediaType,
            string? fileName)
        {
            return new LiveRoomChatMessage
            {
                Id = Guid.NewGuid(),
                LiveRoomId = liveRoomId,
                SenderId = senderId,
                SenderName = senderName,
                Message = message,
                MediaType = mediaType,
                FileName = fileName,
                SentAtUtc = DateTime.UtcNow
            };
        }
    }
}
