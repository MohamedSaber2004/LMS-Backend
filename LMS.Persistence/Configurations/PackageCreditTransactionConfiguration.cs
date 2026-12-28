using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class PackageCreditTransactionConfiguration : IEntityTypeConfiguration<PackageCreditTransaction>
    {
        public void Configure(EntityTypeBuilder<PackageCreditTransaction> builder)
        {
            builder.ToTable("PackageCreditTransactions");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.Type)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(t => t.SessionsDelta)
                .IsRequired();

            builder.Property(t => t.HoursDelta)
                .HasPrecision(6, 2)
                .IsRequired();

            builder.Property(t => t.MonetaryAmountSnapshot)
                .HasPrecision(10, 2)
                .IsRequired();

            builder.Property(t => t.BalanceAfterSessions)
                .IsRequired();

            builder.Property(t => t.Description)
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(t => t.OccurredAtUtc)
                .IsRequired();

            builder.Property(t => t.CreatedBy)
                .IsRequired();

            builder.Property(t => t.Version)
                .IsRowVersion();

            builder.HasIndex(t => t.LearnerPackageId);
            builder.HasIndex(t => new { t.LearnerId, t.OccurredAtUtc });
            builder.HasIndex(t => t.SessionId);
            builder.HasIndex(t => t.IsDeleted);

            builder.HasOne(t => t.LearnerPackage)
                .WithMany()
                .HasForeignKey(t => t.LearnerPackageId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.Learner)
                .WithMany()
                .HasForeignKey(t => t.LearnerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(t => !t.IsDeleted);
        }
    }
}
