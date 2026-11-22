using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class ConversationMessageConfiguration : IEntityTypeConfiguration<ConversationMessage>
    {
        public void Configure(EntityTypeBuilder<ConversationMessage> builder)
        {
            builder.ToTable("ConversationMessages");

            builder.HasKey(message => message.Id);

            builder.Property(message => message.CreatedBy)
                .IsRequired();

            builder.Property(message => message.Version)
                .IsRowVersion();

            builder.Property(message => message.Seq)
                .ValueGeneratedOnAdd()
                .UseIdentityColumn(1, 1);

            builder.Property(message => message.Body)
                .HasMaxLength(2000);

            builder.Property(message => message.MediaKind)
                .HasConversion<int>();

            builder.Property(message => message.AttachmentUrl)
                .HasMaxLength(1000);

            builder.Property(message => message.AttachmentName)
                .HasMaxLength(255);

            builder.HasIndex(message => new { message.ConversationId, message.Seq });

            builder.HasIndex(message => message.SenderUserId);

            builder.HasOne(message => message.Conversation)
                .WithMany(conversation => conversation.Messages)
                .HasForeignKey(message => message.ConversationId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(message => message.SenderUser)
                .WithMany()
                .HasForeignKey(message => message.SenderUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(message => !message.IsDeleted);
        }
    }
}
