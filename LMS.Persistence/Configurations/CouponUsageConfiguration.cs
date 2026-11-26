using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class CouponUsageConfiguration : IEntityTypeConfiguration<CouponUsage>
    {
        public void Configure(EntityTypeBuilder<CouponUsage> builder)
        {
            builder.ToTable("CouponUsages");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.DiscountApplied)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(u => u.OriginalPrice)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(u => u.FinalPrice)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(u => u.UsedAtUtc)
                .IsRequired();

            builder.Property(u => u.CreatedBy)
                .IsRequired();

            builder.Property(u => u.Version)
                .IsRowVersion();

            builder.HasOne(u => u.Coupon)
                .WithMany(c => c.Usages)
                .HasForeignKey(u => u.CouponId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(u => u.Learner)
                .WithMany()
                .HasForeignKey(u => u.LearnerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(u => u.Plan)
                .WithMany()
                .HasForeignKey(u => u.PlanId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(u => u.CouponId);
            builder.HasIndex(u => u.LearnerId);
            builder.HasIndex(u => u.PlanId);
            builder.HasIndex(u => u.UsedAtUtc);
            builder.HasIndex(u => u.IsDeleted);

            builder.HasQueryFilter(u => !u.IsDeleted);
        }
    }
}
