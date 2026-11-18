using LMS.Domain.Enums;

namespace LMS.Application.Features.Onboarding.DTOs
{
    public class InstructorCertificateItemDto
    {
        public Guid Id { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public string OriginalFileName { get; set; } = string.Empty;
        public InstructorCertificateType Type { get; set; }
        public DateTime UploadedAt { get; set; }
    }
}
