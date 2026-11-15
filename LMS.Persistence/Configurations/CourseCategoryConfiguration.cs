using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class CourseCategoryConfiguration : IEntityTypeConfiguration<CourseCategory>
    {
        public void Configure(EntityTypeBuilder<CourseCategory> builder)
        {
            builder.ToTable("CourseCategories");

            builder.HasKey(category => category.Id);

            builder.Property(category => category.Name)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(category => category.Order)
                .IsRequired();

            builder.Property(category => category.CreatedBy)
                .IsRequired();

            builder.Property(category => category.Version)
                .IsRowVersion();

            builder.HasIndex(category => category.Name)
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");

            builder.HasIndex(category => category.Order);
            builder.HasIndex(category => category.IsDeleted);

            builder.HasQueryFilter(category => !category.IsDeleted);
        }
    }
}
