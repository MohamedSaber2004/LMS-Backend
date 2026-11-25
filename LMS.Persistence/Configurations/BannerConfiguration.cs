using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class BannerConfiguration : IEntityTypeConfiguration<Banner>
    {
        public void Configure(EntityTypeBuilder<Banner> builder)
        {
            builder.ToTable("Banners");

            builder.HasKey(b => b.Id);

            builder.Property(b => b.Title)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(b => b.ImageName)
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(b => b.CreatedBy)
                .IsRequired();

            builder.Property(b => b.Version)
                .IsRowVersion();

            builder.HasIndex(b => b.IsActive);
        }
    }
}
