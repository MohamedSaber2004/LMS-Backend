using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class PackageTierInstructor : BaseEntity<Guid>
    {
        public Guid PackageTierId { get; private set; }
        public virtual PackageTier PackageTier { get; private set; } = null!;

        public Guid InstructorId { get; private set; }
        public virtual Instructor Instructor { get; private set; } = null!;

        private PackageTierInstructor() { }

        public static PackageTierInstructor Create(Guid packageTierId, Guid instructorId)
        {
            return new PackageTierInstructor
            {
                PackageTierId = packageTierId,
                InstructorId = instructorId
            };
        }
    }
}
