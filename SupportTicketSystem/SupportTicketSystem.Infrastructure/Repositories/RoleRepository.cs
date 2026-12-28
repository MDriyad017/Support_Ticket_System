using SupportTicketSystem.Application.Interfaces.iRepo;
using SupportTicketSystem.Domain.Entities;
using SupportTicketSystem.Infrastructure.Persistence;

namespace SupportTicketSystem.Infrastructure.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly SupportTicketDbContext _context;

        public RoleRepository(SupportTicketDbContext context)
        {
            _context = context;
        }

        public List<Role> GetRoles()
        {
            return _context.Roles.ToList();
        }
    }
}
