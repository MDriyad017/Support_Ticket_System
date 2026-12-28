using SupportTicketSystem.Application.Dtos;

namespace SupportTicketSystem.Application.Interfaces
{
    public enum UserError
    {
        None,
        EmailTaken,
        UnknownRole,
        UserNotFound,
        Forbidden
    }

    public record UserResult(UserError Error, UserDto? User = null);
}
