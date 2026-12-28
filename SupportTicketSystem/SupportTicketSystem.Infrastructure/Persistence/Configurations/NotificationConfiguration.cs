using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupportTicketSystem.Domain.Entities;

namespace SupportTicketSystem.Infrastructure.Persistence.Configurations
{
    public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.HasKey(x => x.Id);
            // The entity creates its own Id.
            builder.Property(x => x.Id).ValueGeneratedNever();
            builder.HasDiscriminator<string>("Type")
                   .HasValue<StatusChangedNotification>("StatusChanged")
                   .HasValue<AgentReplyNotification>("AgentReply")
                   .HasValue<TicketAssignedNotification>("TicketAssigned");

            builder.HasOne(x => x.User)
                   .WithMany()
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Ticket)
                   .WithMany()
                   .HasForeignKey(x => x.TicketId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
