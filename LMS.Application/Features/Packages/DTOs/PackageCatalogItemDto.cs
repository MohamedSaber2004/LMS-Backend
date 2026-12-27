using LMS.Domain.Enums;

namespace LMS.Application.Features.Packages.DTOs
{
    public class PackageCatalogItemDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public SessionType Type { get; set; }
        public decimal TotalHours { get; set; }
        public int TotalFullSessions { get; set; } // e.g. 4 sessions of 50 mins
        public int TotalHalfSessions { get; set; } // e.g. 8 sessions of 25 mins
        public decimal PricePerHour { get; set; }
        public decimal TotalPrice { get; set; }
        public string Description { get; set; } = string.Empty;
        public int AssignedInstructorsCount { get; set; }
        public List<PackageCatalogInstructorDto> Instructors { get; set; } = new();
    }

    public class PackageCatalogInstructorDto
    {
        public Guid InstructorId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? ProfileImageUrl { get; set; }
    }
}

