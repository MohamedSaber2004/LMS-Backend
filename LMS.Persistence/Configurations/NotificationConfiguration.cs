using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.ToTable("Notifications");
            builder.HasKey(n => n.Id);

            builder.Property(n => n.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(n => n.Body)
                .IsRequired()
                .HasMaxLength(2000);

            builder.Property(n => n.Audience)
                .HasConversion<int>();

            builder.Property(n => n.CreatedBy)
                .IsRequired();

            builder.Property(n => n.Version)
                .IsRowVersion();

            builder.HasOne(n => n.SentByUser)
                .WithMany()
                .HasForeignKey(n => n.SentByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(n => n.CreatedAt);

            builder.HasQueryFilter(n => !n.IsDeleted);
        }
    }
}
