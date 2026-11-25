using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public sealed class SupportTicketConfiguration : IEntityTypeConfiguration<SupportTicket>
    {
        public void Configure(EntityTypeBuilder<SupportTicket> builder)
        {
            builder.ToTable("SupportTickets");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.TicketNumber)
                .HasMaxLength(32)
                .IsRequired();

            builder.HasIndex(t => t.TicketNumber)
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");

            builder.Property(t => t.Category)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(t => t.Priority)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(t => t.Status)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(t => t.Subject)
                .HasMaxLength(250)
                .IsRequired();

            builder.Property(t => t.Description)
                .HasMaxLength(4000)
                .IsRequired();

            builder.Property(t => t.SatisfactionFeedback)
                .HasMaxLength(1000);

            builder.HasIndex(t => t.RequesterId);
            builder.HasIndex(t => t.AssignedToUserId);
            builder.HasIndex(t => t.Status);
            builder.HasIndex(t => t.Priority);
            builder.HasIndex(t => t.Category);
            builder.HasIndex(t => t.CreatedAt);
            builder.HasIndex(t => t.IsDeleted);

            builder.HasOne(t => t.Requester)
                .WithMany()
                .HasForeignKey(t => t.RequesterId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.AssignedToUser)
                .WithMany()
                .HasForeignKey(t => t.AssignedToUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.SupportCategory)
                .WithMany(c => c.Tickets)
                .HasForeignKey(t => t.SupportCategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(t => t.Messages)
                .WithOne(m => m.Ticket)
                .HasForeignKey(m => m.TicketId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(t => t.Attachments)
                .WithOne(a => a.Ticket)
                .HasForeignKey(a => a.TicketId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasQueryFilter(t => !t.IsDeleted);
        }
    }
}
