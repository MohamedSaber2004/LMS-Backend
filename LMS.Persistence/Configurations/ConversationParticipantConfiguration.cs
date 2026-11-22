using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class ConversationParticipantConfiguration : IEntityTypeConfiguration<ConversationParticipant>
    {
        public void Configure(EntityTypeBuilder<ConversationParticipant> builder)
        {
            builder.ToTable("ConversationParticipants");

            builder.HasKey(participant => participant.Id);

            builder.Property(participant => participant.CreatedBy)
                .IsRequired();

            builder.Property(participant => participant.Version)
                .IsRowVersion();

            builder.HasIndex(participant => new { participant.ConversationId, participant.UserId })
                .IsUnique();

            builder.HasIndex(participant => participant.UserId);

            builder.HasOne(participant => participant.Conversation)
                .WithMany(conversation => conversation.Participants)
                .HasForeignKey(participant => participant.ConversationId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(participant => participant.User)
                .WithMany()
                .HasForeignKey(participant => participant.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(participant => !participant.IsDeleted);
        }
    }
}
