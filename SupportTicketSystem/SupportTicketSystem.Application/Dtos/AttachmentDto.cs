namespace SupportTicketSystem.Application.Dtos
{
    public class AttachmentDto
    {
        public required Guid Id { get; set; }
        public required string FileName { get; set; }
        public required string ContentType { get; set; }
        public required long FileSize { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
