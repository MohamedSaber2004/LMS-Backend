using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class TrialPeriodConfiguration : IEntityTypeConfiguration<TrialPeriod>
    {
        public void Configure(EntityTypeBuilder<TrialPeriod> builder)
        {
            builder.ToTable("TrialPeriods");

            builder.HasKey(period => period.Id);

            builder.Property(period => period.Name)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(period => period.StartsAtUtc)
                .IsRequired();

            builder.Property(period => period.EndsAtUtc)
                .IsRequired();

            builder.Property(period => period.SessionsPerLearner)
                .IsRequired();

            builder.Property(period => period.CreatedBy)
                .IsRequired();

            builder.Property(period => period.Version)
                .IsRowVersion();

            builder.HasIndex(period => new { period.IsActive, period.StartsAtUtc, period.EndsAtUtc });
            builder.HasIndex(period => period.IsDeleted);

            builder.HasQueryFilter(period => !period.IsDeleted);
        }
    }
}
