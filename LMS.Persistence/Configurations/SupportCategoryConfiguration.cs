using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class SupportCategoryConfiguration : IEntityTypeConfiguration<SupportCategory>
    {
        public void Configure(EntityTypeBuilder<SupportCategory> builder)
        {
            builder.ToTable("SupportCategories");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(c => c.Description)
                .HasMaxLength(500);

            builder.HasIndex(c => c.Name);
            builder.HasIndex(c => c.Order);
            builder.HasIndex(c => c.IsActive);
            builder.HasIndex(c => c.IsDeleted);

            builder.HasMany(c => c.Tickets)
                .WithOne(t => t.SupportCategory)
                .HasForeignKey(t => t.SupportCategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasQueryFilter(c => !c.IsDeleted);
        }
    }
}
