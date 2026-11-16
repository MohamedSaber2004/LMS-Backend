using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class AiAgentConfiguration : IEntityTypeConfiguration<AiAgent>
    {
        public void Configure(EntityTypeBuilder<AiAgent> builder)
        {
            builder.ToTable("AiAgents");

            builder.HasKey(agent => agent.Id);

            builder.Property(agent => agent.SystemPrompt)
                .HasMaxLength(4000);

            builder.Property(agent => agent.Model)
                .HasMaxLength(100);

            builder.Property(agent => agent.CreatedBy)
                .IsRequired();

            builder.Property(agent => agent.Version)
                .IsRowVersion();

            builder.HasIndex(agent => agent.IsDeleted);

            builder.HasQueryFilter(agent => !agent.IsDeleted);
        }
    }
}
