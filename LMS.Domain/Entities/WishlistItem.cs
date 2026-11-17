using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class WishlistItem : BaseEntity<Guid>
    {
        public Guid LearnerId { get; private set; }
        public virtual Learner Learner { get; private set; } = null!;

        public Guid InstructorId { get; private set; }
        public virtual Instructor Instructor { get; private set; } = null!;

        public static WishlistItem Create(Guid learnerId, Guid instructorId)
        {
            return new WishlistItem
            {
                LearnerId = learnerId,
                InstructorId = instructorId
            };
        }
    }
}
