using SupportTicketSystem.Domain.Entities;

namespace SupportTicketSystem.Application.Interfaces.iRepo
{
    public interface IRoleRepository
    {
        List<Role> GetRoles();
    }
}
