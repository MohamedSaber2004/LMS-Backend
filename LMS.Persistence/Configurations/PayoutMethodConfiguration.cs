using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class PayoutMethodConfiguration : IEntityTypeConfiguration<PayoutMethod>
    {
        public void Configure(EntityTypeBuilder<PayoutMethod> builder)
        {
            builder.ToTable("PayoutMethods");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(p => p.EstimatedArrival)
                .HasMaxLength(150);

            builder.Property(p => p.MinAmount)
                .HasPrecision(12, 2);

            builder.Property(p => p.MaxAmount)
                .HasPrecision(12, 2);

            builder.Property(p => p.FeeValue)
                .HasPrecision(12, 2)
                .HasDefaultValue(0m);

            builder.Property(p => p.IsActive)
                .HasDefaultValue(true);

            builder.Property(p => p.CreatedBy)
                .IsRequired();

            builder.Property(p => p.Version)
                .IsRowVersion();

            builder.HasIndex(p => p.IsActive);
            builder.HasIndex(p => p.IsDeleted);

            builder.HasQueryFilter(p => !p.IsDeleted);
        }
    }
}
