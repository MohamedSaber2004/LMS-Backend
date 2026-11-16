using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class InstructorBanPolicyConfiguration : IEntityTypeConfiguration<InstructorBanPolicy>
    {
        public void Configure(EntityTypeBuilder<InstructorBanPolicy> builder)
        {
            builder.ToTable("InstructorBanPolicies");

            builder.HasKey(policy => policy.Id);

            builder.Property(policy => policy.AutoBanEnabled)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(policy => policy.DurationHours)
                .IsRequired()
                .HasDefaultValue(InstructorBanPolicy.DefaultDurationHours);

            builder.Property(policy => policy.CreatedBy)
                .IsRequired();

            builder.Property(policy => policy.Version)
                .IsRowVersion();

            builder.HasIndex(policy => policy.IsDeleted);

            builder.HasQueryFilter(policy => !policy.IsDeleted);
        }
    }
}
