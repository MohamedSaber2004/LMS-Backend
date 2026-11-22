using LMS.Domain.Common;
using LMS.Domain.Enums;

namespace LMS.Domain.Entities
{
    public class LearnerSubscription : BaseEntity<Guid>
    {
        public Guid LearnerId { get; private set; }
        public virtual Learner Learner { get; private set; } = null!;

        public Guid PlanId { get; private set; }
        public virtual SubscriptionPlan Plan { get; private set; } = null!;

        public Guid? CategoryId { get; private set; }
        public virtual CourseCategory? Category { get; private set; }

        public DateTime StartsAtUtc { get; private set; }

        public DateTime EndsAtUtc { get; private set; }

        public SubscriptionStatus Status { get; private set; } = SubscriptionStatus.Active;

        public static LearnerSubscription Create(
            Guid learnerId,
            Guid planId,
            Guid categoryId,
            DateTime startsAtUtc,
            DateTime endsAtUtc)
        {
            return new LearnerSubscription
            {
                LearnerId = learnerId,
                PlanId = planId,
                CategoryId = categoryId,
                StartsAtUtc = startsAtUtc,
                EndsAtUtc = endsAtUtc,
                Status = SubscriptionStatus.Active
            };
        }

        public void Extend(DateTime newEndsAtUtc)
        {
            EndsAtUtc = newEndsAtUtc;
            Status = SubscriptionStatus.Active;
        }

        public void Cancel()
        {
            Status = SubscriptionStatus.Cancelled;
        }

        public bool IsActiveAt(DateTime instantUtc)
            => Status == SubscriptionStatus.Active
                && StartsAtUtc <= instantUtc
                && EndsAtUtc > instantUtc;
    }
}
