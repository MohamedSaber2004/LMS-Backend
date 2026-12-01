using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class UserFcmTokenConfiguration : IEntityTypeConfiguration<UserFcmToken>
    {
        public void Configure(EntityTypeBuilder<UserFcmToken> builder)
        {
            builder.ToTable("UserFcmTokens");
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Token)
                .IsRequired()
                .HasMaxLength(512);

            builder.Property(t => t.Platform)
                .HasConversion<int?>();

            builder.Property(t => t.DeviceId)
                .HasMaxLength(128);

            builder.Property(t => t.CreatedBy)
                .IsRequired();

            builder.Property(t => t.Version)
                .IsRowVersion();

            builder.HasIndex(t => t.Token)
                .IsUnique();

            builder.HasIndex(t => t.UserId);

            builder.HasOne(t => t.User)
                .WithMany()
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(t => !t.IsDeleted);
        }
    }
}
