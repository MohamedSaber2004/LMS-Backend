using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class WishlistItemConfiguration : IEntityTypeConfiguration<WishlistItem>
    {
        public void Configure(EntityTypeBuilder<WishlistItem> builder)
        {
            builder.ToTable("WishlistItems");

            builder.HasKey(item => item.Id);

            builder.Property(item => item.LearnerId)
                .IsRequired();

            builder.Property(item => item.InstructorId)
                .IsRequired();

            builder.HasOne(item => item.Learner)
                .WithMany()
                .HasForeignKey(item => item.LearnerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(item => item.Instructor)
                .WithMany()
                .HasForeignKey(item => item.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(item => item.CreatedBy)
                .IsRequired();

            builder.Property(item => item.Version)
                .IsRowVersion();

            builder.HasIndex(item => new { item.LearnerId, item.InstructorId })
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");

            builder.HasQueryFilter(item => !item.IsDeleted);
        }
    }
}
