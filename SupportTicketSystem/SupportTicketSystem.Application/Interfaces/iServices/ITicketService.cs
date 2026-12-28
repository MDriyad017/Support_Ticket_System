using SupportTicketSystem.Application.Dtos;

namespace SupportTicketSystem.Application.Interfaces.iServices
{
    public interface ITicketService
    {
        TicketDto? CreateTicket(Guid customerId, CreateTicketDto createTicketDto);
        TicketDto? GetTicketById(Guid id);
        AttachmentDto? AddAttachment(Guid ticketId, Guid customerId, string fileName, long fileSize, Stream content);
    }
}
