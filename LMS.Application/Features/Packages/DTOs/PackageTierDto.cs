using LMS.Domain.Enums;

namespace LMS.Application.Features.Packages.DTOs
{
    public class PackageTierDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public SessionType Type { get; set; }
        public decimal TotalHours { get; set; }
        public int TotalFullSessions { get; set; }
        public int TotalHalfSessions { get; set; }
        public decimal PricePerHour { get; set; }
        public decimal TotalPrice { get; set; }
        public string Description { get; set; } = string.Empty;
        public int AssignedInstructorsCount { get; set; }
    }
}
