using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class AiAgentConversationConfiguration : IEntityTypeConfiguration<AiAgentConversation>
    {
        public void Configure(EntityTypeBuilder<AiAgentConversation> builder)
        {
            builder.ToTable("AiAgentConversations");

            builder.HasKey(conversation => conversation.Id);

            builder.Property(conversation => conversation.CreatedBy)
                .IsRequired();

            builder.Property(conversation => conversation.Version)
                .IsRowVersion();

            builder.HasIndex(conversation => conversation.LearnerId);
            builder.HasIndex(conversation => conversation.AiAgentId);
            builder.HasIndex(conversation => conversation.IsDeleted);

            builder.HasOne(conversation => conversation.Learner)
                .WithMany()
                .HasForeignKey(conversation => conversation.LearnerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(conversation => conversation.AiAgent)
                .WithMany()
                .HasForeignKey(conversation => conversation.AiAgentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(conversation => !conversation.IsDeleted);
        }
    }
}
