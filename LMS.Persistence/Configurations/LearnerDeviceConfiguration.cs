using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class LearnerDeviceConfiguration : IEntityTypeConfiguration<LearnerDevice>
    {
        public void Configure(EntityTypeBuilder<LearnerDevice> builder)
        {
            builder.ToTable("LearnerDevices");

            builder.HasKey(device => device.Id);

            builder.Property(device => device.LearnerId)
                .IsRequired();

            builder.Property(device => device.DeviceKey)
                .IsRequired()
                .HasMaxLength(64);

            builder.Property(device => device.DeviceName)
                .HasMaxLength(255)
                .IsRequired(false);

            builder.Property(device => device.DeviceType)
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(device => device.IsMobile)
                .HasDefaultValue(false)
                .IsRequired(true);

            builder.HasIndex(device => new { device.LearnerId, device.DeviceKey })
                .IsUnique();

            builder.HasIndex(device => device.LearnerId);

            builder.Property(device => device.FirstSeenAt)
                .IsRequired();

            builder.Property(device => device.LastSeenAt)
                .IsRequired();

            builder.Property(device => device.IsActive)
                .HasDefaultValue(true)
                .IsRequired();

            builder.Property(device => device.IsDeleted)
                .HasDefaultValue(false)
                .IsRequired();

            builder.Property(device => device.CreatedBy)
                .IsRequired(false);

            builder.Property(device => device.UpdatedBy)
                .IsRequired(false);

            builder.Property(device => device.DeletedBy)
                .IsRequired(false);

            builder.Property(device => device.CreatedAt)
                .IsRequired();

            builder.Property(device => device.UpdatedAt)
                .IsRequired(false);

            builder.Property(device => device.DeletedAt)
                .IsRequired(false);

            builder.Property(device => device.Version)
                .IsRowVersion();

            builder.HasOne(device => device.Learner)
                .WithMany()
                .HasForeignKey(device => device.LearnerId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(device => device.IsDeleted);

            builder.HasQueryFilter(device => !device.IsDeleted);
        }
    }
}
