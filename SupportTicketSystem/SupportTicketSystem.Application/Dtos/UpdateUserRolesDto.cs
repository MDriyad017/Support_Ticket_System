using System.ComponentModel.DataAnnotations;

namespace SupportTicketSystem.Application.Dtos
{
    public class UpdateUserRolesDto
    {
        [Required, MinLength(1)]
        public required List<string> Roles { get; set; }
    }
}
