using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class PackageTierInstructorConfiguration : IEntityTypeConfiguration<PackageTierInstructor>
    {
        public void Configure(EntityTypeBuilder<PackageTierInstructor> builder)
        {
            builder.ToTable("PackageTierInstructors");

            builder.HasKey(pti => pti.Id);

            builder.Property(pti => pti.CreatedBy)
                .IsRequired();

            builder.Property(pti => pti.Version)
                .IsRowVersion();

            builder.HasIndex(pti => new { pti.PackageTierId, pti.InstructorId })
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");

            builder.HasIndex(pti => pti.InstructorId);
            builder.HasIndex(pti => pti.IsDeleted);

            builder.HasOne(pti => pti.PackageTier)
                .WithMany(t => t.TierInstructors)
                .HasForeignKey(pti => pti.PackageTierId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(pti => pti.Instructor)
                .WithMany(i => i.PackageTierInstructors)
                .HasForeignKey(pti => pti.InstructorId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasQueryFilter(pti => !pti.IsDeleted);
        }
    }
}
