using SupportTicketSystem.Application.Dtos;

namespace SupportTicketSystem.Application.Interfaces.iServices
{
    public interface IAuthService
    {
        AuthResponseDto? Login(LoginDto loginDto);
    }
}
