using SupportTicketSystem.Domain.Enums;

namespace SupportTicketSystem.Application.Dtos
{
    public class TicketDto
    {
        public required Guid Id { get; set; }
        public required Guid CustomerId { get; set; }
        public Guid? AssignedAgentId { get; set; }
        public required Guid CategoryId { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required TicketStatus Status { get; set; }
        public required TicketPriority Priority { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<AttachmentDto> Attachments { get; set; } = new List<AttachmentDto>();
    }
}
