using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupportTicketSystem.Domain.Entities;

namespace SupportTicketSystem.Infrastructure.Persistence.Configurations
{
    public class TicketRatingConfiguration : IEntityTypeConfiguration<TicketRating>
    {
        public void Configure(EntityTypeBuilder<TicketRating> builder)
        {
            builder.HasKey(x => x.Id);
            // The entity creates its own Id.
            builder.Property(x => x.Id).ValueGeneratedNever();
            builder.Property(x => x.Feedback).HasMaxLength(1000);
            builder.HasOne(x => x.Ticket)
                   .WithOne(x => x.Rating)
                   .HasForeignKey<TicketRating>(x => x.TicketId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Customer)
                   .WithMany()
                   .HasForeignKey(x => x.CustomerId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
