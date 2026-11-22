using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class ConversationConfiguration : IEntityTypeConfiguration<Conversation>
    {
        public void Configure(EntityTypeBuilder<Conversation> builder)
        {
            builder.ToTable("Conversations");

            builder.HasKey(conversation => conversation.Id);

            builder.Property(conversation => conversation.CreatedBy)
                .IsRequired();

            builder.Property(conversation => conversation.Version)
                .IsRowVersion();

            builder.Property(conversation => conversation.Type)
                .HasConversion<int>();

            builder.Property(conversation => conversation.DirectKey)
                .HasMaxLength(80);

            builder.HasIndex(conversation => conversation.DirectKey)
                .IsUnique()
                .HasFilter("[DirectKey] IS NOT NULL");

            builder.HasQueryFilter(conversation => !conversation.IsDeleted);
        }
    }
}
