using LMS.Domain.Common;
using LMS.Domain.Enums;

namespace LMS.Domain.Entities
{
    public class InstructorIncident : BaseEntity<Guid>
    {
        public Guid InstructorId { get; private set; }
        public virtual Instructor Instructor { get; private set; } = null!;

        public Guid SessionId { get; private set; }
        public virtual Session Session { get; private set; } = null!;

        public InstructorIncidentType Type { get; private set; }
        public InstructorIncidentAction Action { get; private set; }
        public string? Reason { get; private set; }
        public DateTime OccurredAtUtc { get; private set; }

        public bool IsExcused { get; private set; }
        public Guid? ReviewedByUserId { get; private set; }
        public DateTime? ReviewedAtUtc { get; private set; }
        public string? AdminNotes { get; private set; }

        private InstructorIncident()
        {
        }

        public static InstructorIncident Create(
            Guid instructorId,
            Guid sessionId,
            InstructorIncidentType type,
            InstructorIncidentAction action,
            string? reason,
            DateTime? occurredAtUtc = null)
        {
            return new InstructorIncident
            {
                InstructorId = instructorId,
                SessionId = sessionId,
                Type = type,
                Action = action,
                Reason = reason,
                OccurredAtUtc = occurredAtUtc ?? DateTime.UtcNow,
                IsExcused = action == InstructorIncidentAction.Excused
            };
        }

        public void Excuse(Guid reviewedByUserId, string? adminNotes = null)
        {
            IsExcused = true;
            Action = InstructorIncidentAction.Excused;
            ReviewedByUserId = reviewedByUserId;
            ReviewedAtUtc = DateTime.UtcNow;
            AdminNotes = adminNotes;
        }

        public void Resolve(Guid reviewedByUserId, InstructorIncidentAction action, string? adminNotes = null)
        {
            Action = action;
            IsExcused = action == InstructorIncidentAction.Excused;
            ReviewedByUserId = reviewedByUserId;
            ReviewedAtUtc = DateTime.UtcNow;
            AdminNotes = adminNotes;
        }
    }
}
