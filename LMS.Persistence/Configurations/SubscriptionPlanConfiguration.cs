using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class SubscriptionPlanConfiguration : IEntityTypeConfiguration<SubscriptionPlan>
    {
        public void Configure(EntityTypeBuilder<SubscriptionPlan> builder)
        {
            builder.ToTable("SubscriptionPlans");

            builder.HasKey(plan => plan.Id);

            builder.Property(plan => plan.Name)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(plan => plan.Description)
                .HasMaxLength(1000);

            builder.Property(plan => plan.Price)
                .HasPrecision(10, 2)
                .IsRequired();

            builder.Property(plan => plan.DurationDays)
                .IsRequired();

            builder.Property(plan => plan.DeviceLimit)
                .IsRequired();

            builder.Property(plan => plan.CreatedBy)
                .IsRequired();

            builder.Property(plan => plan.Version)
                .IsRowVersion();

            builder.HasOne(plan => plan.Category)
                .WithMany()
                .HasForeignKey(plan => plan.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(plan => plan.CategoryId);
            builder.HasIndex(plan => plan.IsActive);
            builder.HasIndex(plan => plan.IsDeleted);

            builder.HasQueryFilter(plan => !plan.IsDeleted);
        }
    }
}
