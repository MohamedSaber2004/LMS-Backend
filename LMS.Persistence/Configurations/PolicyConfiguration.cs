using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class PolicyConfiguration : IEntityTypeConfiguration<Policy>
    {
        public void Configure(EntityTypeBuilder<Policy> builder)
        {
            builder.ToTable("Policies");

            builder.HasKey(policy => policy.Id);

            builder.Property(policy => policy.Type)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(policy => policy.Audience)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(policy => policy.Title)
                .HasMaxLength(200)
                .IsRequired();

            builder.OwnsMany(policy => policy.Sections, sections =>
            {
                sections.ToJson();

                sections.Property(section => section.Title)
                    .HasMaxLength(200)
                    .IsRequired();

                sections.Property(section => section.Body)
                    .IsRequired();
            });

            builder.Property(policy => policy.CreatedBy)
                .IsRequired();

            builder.Property(policy => policy.Version)
                .IsRowVersion();

            builder.HasIndex(policy => new { policy.Type, policy.Audience })
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");

            builder.HasQueryFilter(policy => !policy.IsDeleted);
        }
    }
}
