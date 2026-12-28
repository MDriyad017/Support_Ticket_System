using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupportTicketSystem.Domain.Entities;

namespace SupportTicketSystem.Infrastructure.Persistence.Configurations
{
    public class AttachmentConfiguration : IEntityTypeConfiguration<Attachment>
    {
        public void Configure(EntityTypeBuilder<Attachment> builder)
        {
            builder.HasKey(x => x.Id);
            // The entity creates its own Id.
            builder.Property(x => x.Id).ValueGeneratedNever();
            builder.Property(x => x.FileName).IsRequired().HasMaxLength(255);
            builder.Property(x => x.FilePath).IsRequired();
            builder.Property(x => x.ContentType).IsRequired().HasMaxLength(100);

            builder.HasOne(x => x.Ticket)
                   .WithMany(x => x.Attachments)
                   .HasForeignKey(x => x.TicketId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.UploadedBy)
                   .WithMany()
                   .HasForeignKey(x => x.UploadedById)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
