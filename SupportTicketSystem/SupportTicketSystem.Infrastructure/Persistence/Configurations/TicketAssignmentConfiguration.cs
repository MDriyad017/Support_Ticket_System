using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupportTicketSystem.Domain.Entities;

namespace SupportTicketSystem.Infrastructure.Persistence.Configurations
{
    public class TicketAssignmentConfiguration : IEntityTypeConfiguration<TicketAssignment>
    {
        public void Configure(EntityTypeBuilder<TicketAssignment> builder)
        {
            builder.HasKey(x => x.Id);
            // The entity creates its own Id.
            builder.Property(x => x.Id).ValueGeneratedNever();
            builder.HasOne(x => x.Ticket)
                   .WithMany(x => x.Assignments)
                   .HasForeignKey(x => x.TicketId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Agent)
                   .WithMany()
                   .HasForeignKey(x => x.AgentId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.AssignedBy)
                   .WithMany()
                   .HasForeignKey(x => x.AssignedById)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
