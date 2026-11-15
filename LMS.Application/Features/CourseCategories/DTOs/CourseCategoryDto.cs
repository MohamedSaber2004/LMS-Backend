namespace LMS.Application.Features.CourseCategories.DTOs
{
    public class CourseCategoryDto
    {
        public CourseCategoryDto() { }

        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Order { get; set; }
        public bool IsActive { get; set; }
        public int CourseCount { get; set; }
    }
}
