namespace LMS.Application.Features.SupportCategories.DTOs
{
    public class SupportCategoryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int Order { get; set; }
        public bool IsActive { get; set; }
        public int TicketsCount { get; set; }
    }
}
