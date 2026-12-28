using SupportTicketSystem.Application.Dtos;

namespace SupportTicketSystem.Application.Interfaces.iServices
{
    public interface ITokenService
    {
        (string, DateTime) GetToken(UserDto user, IEnumerable<string> permissions);
    }
}
