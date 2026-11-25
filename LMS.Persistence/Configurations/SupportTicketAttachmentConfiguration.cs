using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class SupportTicketAttachmentConfiguration : IEntityTypeConfiguration<SupportTicketAttachment>
    {
        public void Configure(EntityTypeBuilder<SupportTicketAttachment> builder)
        {
            builder.ToTable("SupportTicketAttachments");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.FileName)
                .HasMaxLength(256)
                .IsRequired();

            builder.Property(a => a.FileUrl)
                .HasMaxLength(1000)
                .IsRequired();

            builder.Property(a => a.FileType)
                .HasMaxLength(100)
                .IsRequired();

            builder.HasIndex(a => a.TicketId);
            builder.HasIndex(a => a.MessageId);
            builder.HasIndex(a => a.IsDeleted);

            builder.HasQueryFilter(a => !a.IsDeleted);
        }
    }
}
