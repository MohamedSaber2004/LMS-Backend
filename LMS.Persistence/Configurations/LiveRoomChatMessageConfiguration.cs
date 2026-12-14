using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public class LiveRoomChatMessageConfiguration : IEntityTypeConfiguration<LiveRoomChatMessage>
    {
        public void Configure(EntityTypeBuilder<LiveRoomChatMessage> builder)
        {
            builder.ToTable("LiveRoomChatMessages");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.SenderName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Message)
                .HasMaxLength(4000);

            builder.Property(x => x.FileName)
                .HasMaxLength(500);

            builder.Property(x => x.SentAtUtc)
                .IsRequired();

            builder.HasOne(x => x.LiveRoom)
                .WithMany()
                .HasForeignKey(x => x.LiveRoomId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => new { x.LiveRoomId, x.SentAtUtc });
        }
    }
}
