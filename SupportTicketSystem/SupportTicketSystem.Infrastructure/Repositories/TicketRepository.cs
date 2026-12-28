using Microsoft.EntityFrameworkCore;
using SupportTicketSystem.Application.Interfaces.iRepo;
using SupportTicketSystem.Domain.Entities;
using SupportTicketSystem.Infrastructure.Persistence;

namespace SupportTicketSystem.Infrastructure.Repositories
{
    public class TicketRepository : ITicketRepository
    {
        private readonly SupportTicketDbContext _context;

        public TicketRepository(SupportTicketDbContext context)
        {
            _context = context;
        }

        public Ticket AddTicket(Ticket ticket)
        {
            _context.Tickets.Add(ticket);
            _context.SaveChanges();
            return ticket;
        }

        public Ticket? GetTicketById(Guid id)
        {
            return _context.Tickets
                .Include(t => t.Attachments)
                .SingleOrDefault(t => t.Id == id);
        }

        public Attachment AddAttachment(Attachment attachment)
        {
            _context.Attachments.Add(attachment);
            _context.SaveChanges();
            return attachment;
        }

        public int CountAttachments(Guid ticketId)
        {
            return _context.Attachments.Count(a => a.TicketId == ticketId);
        }
    }
}
