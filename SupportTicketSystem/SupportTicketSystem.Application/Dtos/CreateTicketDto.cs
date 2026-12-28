using System.ComponentModel.DataAnnotations;

namespace SupportTicketSystem.Application.Dtos
{
    public class CreateTicketDto
    {
        [Required, StringLength(150)]
        public required string Title { get; set; }

        [Required, StringLength(4000)]
        public required string Description { get; set; }

        public required Guid CategoryId { get; set; }
    }
}
