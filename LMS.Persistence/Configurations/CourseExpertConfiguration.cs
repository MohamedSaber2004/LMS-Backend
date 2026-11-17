using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class CourseExpertConfiguration : IEntityTypeConfiguration<CourseExpert>
    {
        public void Configure(EntityTypeBuilder<CourseExpert> builder)
        {
            builder.ToTable("CourseExperts");

            builder.HasKey(expert => expert.Id);

            builder.Property(expert => expert.Name)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(expert => expert.YearsOfExperience)
                .IsRequired(false);

            builder.Property(expert => expert.Education)
                .HasMaxLength(300);

            builder.Property(expert => expert.Contact)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(expert => expert.CreatedBy)
                .IsRequired();

            builder.Property(expert => expert.Version)
                .IsRowVersion();

            builder.HasIndex(expert => expert.CourseId);
            builder.HasIndex(expert => expert.IsDeleted);

            builder.HasOne(expert => expert.Course)
                .WithMany(course => course.Experts)
                .HasForeignKey(expert => expert.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasQueryFilter(expert => !expert.IsDeleted);
        }
    }
}
