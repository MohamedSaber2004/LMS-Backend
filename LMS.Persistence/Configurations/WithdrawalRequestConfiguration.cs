using LMS.Domain.Entities;
using LMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class WithdrawalRequestConfiguration : IEntityTypeConfiguration<WithdrawalRequest>
    {
        public void Configure(EntityTypeBuilder<WithdrawalRequest> builder)
        {
            builder.ToTable("WithdrawalRequests");

            builder.HasKey(w => w.Id);

            builder.Property(w => w.AccountDetails)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(w => w.RequestedAmount)
                .HasPrecision(12, 2);

            builder.Property(w => w.FeeAmount)
                .HasPrecision(12, 2)
                .HasDefaultValue(0m);

            builder.Property(w => w.NetAmount)
                .HasPrecision(12, 2);

            builder.Property(w => w.Status)
                .HasDefaultValue(WithdrawalRequestStatus.Pending);

            builder.Property(w => w.Note)
                .HasMaxLength(1000);

            builder.Property(w => w.ReferenceNumber)
                .HasMaxLength(200);

            builder.Property(w => w.FailureOrRejectionReason)
                .HasMaxLength(1000);

            builder.Property(w => w.CreatedBy)
                .IsRequired();

            builder.Property(w => w.Version)
                .IsRowVersion();

            builder.HasIndex(w => w.InstructorId);
            builder.HasIndex(w => w.WalletId);
            builder.HasIndex(w => w.Status);
            builder.HasIndex(w => w.IsDeleted);

            builder.HasOne(w => w.Instructor)
                .WithMany()
                .HasForeignKey(w => w.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(w => w.Wallet)
                .WithMany()
                .HasForeignKey(w => w.WalletId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(w => w.PayoutMethod)
                .WithMany()
                .HasForeignKey(w => w.PayoutMethodId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(w => !w.IsDeleted);
        }
    }
}
