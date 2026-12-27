using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class GeneralPolicyConfiguration : IEntityTypeConfiguration<GeneralPolicy>
    {
        public void Configure(EntityTypeBuilder<GeneralPolicy> builder)
        {
            builder.ToTable("GeneralPolicies");

            builder.HasKey(policy => policy.Id);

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

            builder.HasQueryFilter(policy => !policy.IsDeleted);
        }
    }
}
