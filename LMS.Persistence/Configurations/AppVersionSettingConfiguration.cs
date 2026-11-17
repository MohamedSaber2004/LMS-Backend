using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class AppVersionSettingConfiguration : IEntityTypeConfiguration<AppVersionSetting>
    {
        public void Configure(EntityTypeBuilder<AppVersionSetting> builder)
        {
            builder.ToTable("AppVersionSettings");

            builder.HasKey(setting => setting.Id);

            builder.Property(setting => setting.Platform)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(setting => setting.LatestVersion)
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(setting => setting.MinimumVersion)
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(setting => setting.CreatedBy)
                .IsRequired();

            builder.Property(setting => setting.Version)
                .IsRowVersion();

            builder.HasIndex(setting => setting.Platform)
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");

            builder.HasQueryFilter(setting => !setting.IsDeleted);
        }
    }
}
