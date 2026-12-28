using SupportTicketSystem.Domain.Entities;

namespace SupportTicketSystem.Application.Interfaces.iRepo
{
    public interface ITicketRepository
    {
        Ticket AddTicket(Ticket ticket);
        Ticket? GetTicketById(Guid id);
        Attachment AddAttachment(Attachment attachment);
        int CountAttachments(Guid ticketId);
    }
}
