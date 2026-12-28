using Microsoft.EntityFrameworkCore;
using SupportTicketSystem.Application.Interfaces.iRepo;
using SupportTicketSystem.Domain.Entities;
using SupportTicketSystem.Infrastructure.Persistence;

namespace SupportTicketSystem.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly SupportTicketDbContext _context;

        public UserRepository(SupportTicketDbContext context)
        {
            _context = context;
        }

        public User AddUser(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
            return user;
        }

        // Loaded entities are tracked, so saving is enough.
        public void SaveChanges()
        {
            _context.SaveChanges();
        }

        public User? GetUserById(Guid id)
        {
            return UsersWithRoles().SingleOrDefault(u => u.Id == id);
        }

        // Emails are stored in lower case.
        public User? GetUserByEmail(string email)
        {
            var normalized = email.Trim().ToLowerInvariant();
            return UsersWithRoles().SingleOrDefault(u => u.Email == normalized);
        }

        public List<User> GetUsers()
        {
            return UsersWithRoles().ToList();
        }

        private IQueryable<User> UsersWithRoles()
        {
            return _context.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .ThenInclude(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission);
        }
    }
}
