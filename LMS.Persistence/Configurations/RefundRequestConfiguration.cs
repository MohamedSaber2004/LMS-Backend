using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public class RefundRequestConfiguration : IEntityTypeConfiguration<RefundRequest>
    {
        public void Configure(EntityTypeBuilder<RefundRequest> builder)
        {
            builder.ToTable("RefundRequests");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.RequestedAmount)
                .HasPrecision(18, 2);

            builder.Property(x => x.ApprovedAmount)
                .HasPrecision(18, 2);

            builder.Property(x => x.LearnerReason)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(x => x.RefundTransactionReference)
                .HasMaxLength(200);

            builder.Property(x => x.AdminDecisionNotes)
                .HasMaxLength(1000);

            builder.HasOne(x => x.Learner)
                .WithMany()
                .HasForeignKey(x => x.LearnerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.LearnerPackage)
                .WithMany()
                .HasForeignKey(x => x.LearnerPackageId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.LearnerPackageId, x.Status });
            builder.HasIndex(x => x.LearnerId);
            builder.HasIndex(x => x.Status);
        }
    }
}
