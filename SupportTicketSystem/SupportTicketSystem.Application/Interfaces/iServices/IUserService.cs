using SupportTicketSystem.Application.Dtos;

namespace SupportTicketSystem.Application.Interfaces.iServices
{
    public interface IUserService
    {
        UserResult CreateUser(CreateUserDto createUserDto, bool isSuperAdmin);
        UserDto? GetUserById(Guid id);
        List<UserDto> GetUsers();
        UserResult UpdateUserRoles(Guid id, List<string> roles, Guid currentUserId, bool isSuperAdmin);
    }
}
