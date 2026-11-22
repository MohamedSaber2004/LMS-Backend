using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class LearnerSubscriptionConfiguration : IEntityTypeConfiguration<LearnerSubscription>
    {
        public void Configure(EntityTypeBuilder<LearnerSubscription> builder)
        {
            builder.ToTable("LearnerSubscriptions");

            builder.HasKey(subscription => subscription.Id);

            builder.Property(subscription => subscription.StartsAtUtc)
                .IsRequired();

            builder.Property(subscription => subscription.EndsAtUtc)
                .IsRequired();

            builder.Property(subscription => subscription.Status)
                .IsRequired();

            builder.Property(subscription => subscription.CreatedBy)
                .IsRequired();

            builder.Property(subscription => subscription.Version)
                .IsRowVersion();

            builder.HasOne(subscription => subscription.Learner)
                .WithMany()
                .HasForeignKey(subscription => subscription.LearnerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(subscription => subscription.Plan)
                .WithMany(plan => plan.Subscriptions)
                .HasForeignKey(subscription => subscription.PlanId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(subscription => subscription.Category)
                .WithMany()
                .HasForeignKey(subscription => subscription.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(subscription => subscription.LearnerId);
            builder.HasIndex(subscription => subscription.PlanId);
            builder.HasIndex(subscription => subscription.CategoryId);
            builder.HasIndex(subscription => subscription.Status);
            builder.HasIndex(subscription => new { subscription.LearnerId, subscription.Status, subscription.EndsAtUtc });
            builder.HasIndex(subscription => subscription.IsDeleted);

            builder.HasQueryFilter(subscription => !subscription.IsDeleted);
        }
    }
}
