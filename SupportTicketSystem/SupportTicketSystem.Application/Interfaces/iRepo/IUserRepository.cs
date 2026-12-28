using SupportTicketSystem.Domain.Entities;

namespace SupportTicketSystem.Application.Interfaces.iRepo
{
    public interface IUserRepository
    {
        User AddUser(User user);
        void SaveChanges();
        User? GetUserById(Guid id);
        User? GetUserByEmail(string email);
        List<User> GetUsers();
    }
}
