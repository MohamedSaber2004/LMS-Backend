using LMS.Domain.Enums;

namespace LMS.Application.Features.InstructorIncidents.DTOs
{
    public class InstructorIncidentDto
    {
        public Guid Id { get; set; }
        public Guid InstructorId { get; set; }
        public string InstructorName { get; set; } = string.Empty;
        public Guid SessionId { get; set; }
        public InstructorIncidentType Type { get; set; }
        public InstructorIncidentAction Action { get; set; }
        public string? Reason { get; set; }
        public DateTime OccurredAtUtc { get; set; }
        public bool IsExcused { get; set; }
        public Guid? ReviewedByUserId { get; set; }
        public DateTime? ReviewedAtUtc { get; set; }
        public string? AdminNotes { get; set; }
    }
}
