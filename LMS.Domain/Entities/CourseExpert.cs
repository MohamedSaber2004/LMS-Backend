using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class CourseExpert : BaseEntity<Guid>
    {
        public Guid CourseId { get; private set; }

        public virtual Course Course { get; private set; } = null!;

        public string Name { get; private set; } = string.Empty;

        public int? YearsOfExperience { get; private set; }

        public string? Education { get; private set; }

        public string? Contact { get; private set; }

        public virtual ICollection<CourseExpertCertificate> Certificates { get; private set; }
            = new List<CourseExpertCertificate>();

        public static CourseExpert Create(
            Guid courseId,
            string name,
            int? yearsOfExperience,
            string? education,
            string? contact,
            IEnumerable<string> certificateFileNames)
        {
            var expert = new CourseExpert
            {
                CourseId = courseId,
                Name = name,
                YearsOfExperience = yearsOfExperience,
                Education = education,
                Contact = contact
            };

            foreach (var fileName in certificateFileNames)
            {
                expert.Certificates.Add(CourseExpertCertificate.Create(expert.Id, fileName));
            }

            return expert;
        }

        public void Update(
            string name,
            int? yearsOfExperience,
            string? education,
            string? contact)
        {
            Name = name;
            YearsOfExperience = yearsOfExperience;
            Education = education;
            Contact = contact;
        }

        public void AddCertificates(IEnumerable<string> fileNames)
        {
            foreach (var fileName in fileNames)
            {
                Certificates.Add(CourseExpertCertificate.Create(Id, fileName));
            }
        }

        public IReadOnlyCollection<string> RemoveCertificates(IEnumerable<string> fileNames)
        {
            var names = fileNames.ToHashSet(StringComparer.OrdinalIgnoreCase);
            var removed = Certificates
                .Where(certificate => names.Contains(certificate.FileName))
                .ToArray();

            foreach (var certificate in removed)
            {
                Certificates.Remove(certificate);
            }

            return removed.Select(certificate => certificate.FileName).ToArray();
        }
    }
}
