using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class LearnerDevicePolicyConfiguration : IEntityTypeConfiguration<LearnerDevicePolicy>
    {
        public void Configure(EntityTypeBuilder<LearnerDevicePolicy> builder)
        {
            builder.ToTable("LearnerDevicePolicies");

            builder.HasKey(policy => policy.Id);

            builder.Property(policy => policy.InactivityDays)
                .IsRequired()
                .HasDefaultValue(LearnerDevicePolicy.DefaultInactivityDays);

            builder.Property(policy => policy.CreatedBy)
                .IsRequired();

            builder.Property(policy => policy.Version)
                .IsRowVersion();

            builder.HasIndex(policy => policy.IsDeleted);

            builder.HasQueryFilter(policy => !policy.IsDeleted);
        }
    }
}
