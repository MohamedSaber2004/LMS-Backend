using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class CourseExpertCertificateConfiguration
        : IEntityTypeConfiguration<CourseExpertCertificate>
    {
        public void Configure(EntityTypeBuilder<CourseExpertCertificate> builder)
        {
            builder.ToTable("CourseExpertCertificates");

            builder.HasKey(certificate => certificate.Id);

            builder.Property(certificate => certificate.FileName)
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(certificate => certificate.CreatedBy)
                .IsRequired();

            builder.Property(certificate => certificate.Version)
                .IsRowVersion();

            builder.HasIndex(certificate => certificate.CourseExpertId);
            builder.HasIndex(certificate => certificate.IsDeleted);

            builder.HasOne(certificate => certificate.Expert)
                .WithMany(expert => expert.Certificates)
                .HasForeignKey(certificate => certificate.CourseExpertId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasQueryFilter(certificate => !certificate.IsDeleted);
        }
    }
}
