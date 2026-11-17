using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class CourseExpertCertificate : BaseEntity<Guid>
    {
        public Guid CourseExpertId { get; private set; }

        public virtual CourseExpert Expert { get; private set; } = null!;

        public string FileName { get; private set; } = string.Empty;

        public static CourseExpertCertificate Create(Guid courseExpertId, string fileName)
        {
            return new CourseExpertCertificate
            {
                CourseExpertId = courseExpertId,
                FileName = fileName
            };
        }
    }
}
