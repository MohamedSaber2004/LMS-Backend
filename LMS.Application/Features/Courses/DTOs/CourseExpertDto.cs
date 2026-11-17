namespace LMS.Application.Features.Courses.DTOs
{
    public class CourseExpertDto
    {
        public CourseExpertDto() { }

        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? YearsOfExperience { get; set; }
        public string? Education { get; set; }
        public IReadOnlyCollection<string> Certificates { get; set; } = Array.Empty<string>();
        public string? Contact { get; set; }
    }
}
