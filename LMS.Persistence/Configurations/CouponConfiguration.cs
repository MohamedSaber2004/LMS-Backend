using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class CouponConfiguration : IEntityTypeConfiguration<Coupon>
    {
        public void Configure(EntityTypeBuilder<Coupon> builder)
        {
            builder.ToTable("Coupons");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Code)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(c => c.DiscountType)
                .IsRequired();

            builder.Property(c => c.DiscountValue)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(c => c.MinPlanPrice)
                .HasPrecision(18, 2);

            builder.Property(c => c.CreatedBy)
                .IsRequired();

            builder.Property(c => c.Version)
                .IsRowVersion();

            builder.HasOne(c => c.SpecificPlan)
                .WithMany()
                .HasForeignKey(c => c.SpecificPlanId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(c => c.CreatedByUser)
                .WithMany()
                .HasForeignKey(c => c.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(c => c.Usages)
                .WithOne(u => u.Coupon)
                .HasForeignKey(u => u.CouponId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(c => c.Code);
            builder.HasIndex(c => c.IsActive);
            builder.HasIndex(c => c.IsDeleted);
            builder.HasIndex(c => c.ExpiryDateUtc);
            builder.HasIndex(c => c.SpecificPlanId);

            builder.HasQueryFilter(c => !c.IsDeleted);
        }
    }
}
