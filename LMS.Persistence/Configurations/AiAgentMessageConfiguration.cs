using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class AiAgentMessageConfiguration : IEntityTypeConfiguration<AiAgentMessage>
    {
        public void Configure(EntityTypeBuilder<AiAgentMessage> builder)
        {
            builder.ToTable("AiAgentMessages");

            builder.HasKey(message => message.Id);

            builder.Property(message => message.Role)
                .IsRequired();

            builder.Property(message => message.Content)
                .IsRequired();

            builder.Property(message => message.CreatedBy)
                .IsRequired();

            builder.Property(message => message.Version)
                .IsRowVersion();

            builder.HasIndex(message => message.ConversationId);
            builder.HasIndex(message => message.IsDeleted);

            builder.HasOne(message => message.Conversation)
                .WithMany(conversation => conversation.Messages)
                .HasForeignKey(message => message.ConversationId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasQueryFilter(message => !message.IsDeleted);
        }
    }
}
