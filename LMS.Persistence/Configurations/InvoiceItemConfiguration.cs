using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class InvoiceItemConfiguration : IEntityTypeConfiguration<InvoiceItem>
    {
        public void Configure(EntityTypeBuilder<InvoiceItem> builder)
        {
            builder.ToTable("InvoiceItems");

            builder.HasKey(ii => ii.Id);

            builder.Property(ii => ii.Description)
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(ii => ii.Quantity)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(ii => ii.UnitPrice)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(ii => ii.LineTotal)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(ii => ii.CreatedBy)
                .IsRequired();

            builder.Property(ii => ii.Version)
                .IsRowVersion();

            builder.HasOne(ii => ii.Invoice)
                .WithMany(i => i.Items)
                .HasForeignKey(ii => ii.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(ii => ii.InvoiceId);
            builder.HasIndex(ii => ii.IsDeleted);

            builder.HasQueryFilter(ii => !ii.IsDeleted);
        }
    }
}
