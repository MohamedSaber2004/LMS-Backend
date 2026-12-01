using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class NotificationRecipientConfiguration : IEntityTypeConfiguration<NotificationRecipient>
    {
        public void Configure(EntityTypeBuilder<NotificationRecipient> builder)
        {
            builder.ToTable("NotificationRecipients");
            builder.HasKey(r => r.Id);

            builder.Property(r => r.CreatedBy)
                .IsRequired();

            builder.Property(r => r.Version)
                .IsRowVersion();

            builder.HasIndex(r => new { r.NotificationId, r.UserId })
                .IsUnique();

            builder.HasIndex(r => new { r.UserId, r.IsRead });

            builder.HasOne(r => r.Notification)
                .WithMany(n => n.Recipients)
                .HasForeignKey(r => r.NotificationId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(r => !r.IsDeleted);
        }
    }
}
