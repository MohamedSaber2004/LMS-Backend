using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            builder.ToTable("Invoices");

            builder.HasKey(i => i.Id);

            builder.Property(i => i.InvoiceNumber)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(i => i.Currency)
                .HasMaxLength(10)
                .IsRequired()
                .HasDefaultValue("USD");

            builder.Property(i => i.SubTotal)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(i => i.DiscountAmount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(i => i.TaxAmount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(i => i.TotalAmount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(i => i.Status)
                .IsRequired();

            builder.Property(i => i.IssuedAtUtc)
                .IsRequired();

            builder.Property(i => i.Notes)
                .HasMaxLength(1000);

            builder.Property(i => i.CreatedBy)
                .IsRequired();

            builder.Property(i => i.Version)
                .IsRowVersion();

            builder.HasOne(i => i.Learner)
                .WithMany()
                .HasForeignKey(i => i.LearnerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(i => i.Items)
                .WithOne(ii => ii.Invoice)
                .HasForeignKey(ii => ii.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(i => i.InvoiceNumber)
                .IsUnique();

            builder.HasIndex(i => i.LearnerId);
            builder.HasIndex(i => i.Status);
            builder.HasIndex(i => i.IssuedAtUtc);
            builder.HasIndex(i => i.IsDeleted);

            builder.HasQueryFilter(i => !i.IsDeleted);
        }
    }
}
