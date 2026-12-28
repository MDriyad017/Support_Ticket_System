using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SupportTicketSystem.Application.Interfaces;
using SupportTicketSystem.Domain.Constants;
using SupportTicketSystem.Domain.Entities;
using SupportTicketSystem.Infrastructure.Persistence;

namespace SupportTicketSystem.Api.Data
{
    public class SuperAdminSeeder
    {
        public static void Seed(IServiceProvider services, SuperAdminSettings? settings)
        {
            using var scope = services.CreateScope();
            var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(SuperAdminSeeder));

            if (settings is null || string.IsNullOrWhiteSpace(settings.Email))
            {
                logger.LogWarning("No SuperAdmin:Email is configured. Skipping the super admin seed.");
                return;
            }

            var context = scope.ServiceProvider.GetRequiredService<SupportTicketDbContext>();
            var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

            var superAdminRole = context.Roles.Single(r => r.Name == RoleNames.SuperAdmin);
            var email = settings.Email.Trim().ToLowerInvariant();

            // 1. Configuration is the only source of super admins: demote everyone else.
            var demoted = context.UserRoles
                .Where(ur => ur.RoleId == superAdminRole.Id && ur.User.Email != email)
                .ToList();
            context.UserRoles.RemoveRange(demoted);

            // 2. Find the account, or create it.
            var user = context.Users
                .Include(u => u.UserRoles)
                .SingleOrDefault(u => u.Email == email);

            if (user is null)
            {
                if (string.IsNullOrWhiteSpace(settings.Password))
                {
                    logger.LogError("Set SuperAdmin:Password (8+ characters) to create the account {Email}.", email);
                    context.SaveChanges(); // still save the demotions
                    return;
                }

                user = new User
                {
                    FirstName = settings.FirstName.Trim(),
                    LastName = settings.LastName.Trim(),
                    Email = email,
                    PasswordHash = passwordHasher.Hash(settings.Password)
                };

                context.Users.Add(user);
            }

            // 3. Make sure the account has the role.
            if (!user.UserRoles.Any(ur => ur.RoleId == superAdminRole.Id))
            {
                context.UserRoles.Add(new UserRole(Guid.NewGuid()) { UserId = user.Id, RoleId = superAdminRole.Id });
            }

            context.SaveChanges();
            logger.LogInformation("The super admin is {Email}.", email);
        }
    }
}
