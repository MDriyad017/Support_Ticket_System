using SupportTicketSystem.Application.Dtos;
using SupportTicketSystem.Application.Interfaces;
using SupportTicketSystem.Application.Interfaces.iRepo;
using SupportTicketSystem.Application.Interfaces.iServices;
using SupportTicketSystem.Application.Mappings;
using SupportTicketSystem.Domain.Constants;
using SupportTicketSystem.Domain.Entities;

namespace SupportTicketSystem.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IPasswordHasher _passwordHasher;

        public UserService(
            IUserRepository userRepository,
            IRoleRepository roleRepository,
            IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _passwordHasher = passwordHasher;
        }

        public UserResult CreateUser(CreateUserDto createUserDto, bool isSuperAdmin)
        {
            var roles = FindRoles(createUserDto.Roles);

            if (roles == null)
            {
                return new UserResult(UserError.UnknownRole);
            }

            if (!CanGrant(roles.Select(r => r.Name), isSuperAdmin))
            {
                return new UserResult(UserError.Forbidden);
            }

            var email = createUserDto.Email.Trim().ToLowerInvariant();

            if (_userRepository.GetUserByEmail(email) != null)
            {
                return new UserResult(UserError.EmailTaken);
            }

            var user = new User()
            {
                FirstName = createUserDto.FirstName.Trim(),
                LastName = createUserDto.LastName.Trim(),
                Email = email,
                PasswordHash = _passwordHasher.Hash(createUserDto.Password)
            };

            foreach (var role in roles)
            {
                user.UserRoles.Add(new UserRole(Guid.NewGuid()) { RoleId = role.Id, Role = role });
            }

            _userRepository.AddUser(user);

            return new UserResult(UserError.None, user.ToDto());
        }

        public UserDto? GetUserById(Guid id)
        {
            return _userRepository.GetUserById(id)?.ToDto();
        }

        public List<UserDto> GetUsers()
        {
            return _userRepository.GetUsers()
                .OrderBy(u => u.CreatedAt)
                .Select(u => u.ToDto())
                .ToList();
        }

        public UserResult UpdateUserRoles(Guid id, List<string> roleNames, Guid currentUserId, bool isSuperAdmin)
        {
            // Nobody changes their own roles.
            if (id == currentUserId)
            {
                return new UserResult(UserError.Forbidden);
            }

            var roles = FindRoles(roleNames);

            if (roles == null)
            {
                return new UserResult(UserError.UnknownRole);
            }

            var user = _userRepository.GetUserById(id);

            if (user == null)
            {
                return new UserResult(UserError.UserNotFound);
            }

            // Both the old and the new roles must be ones the caller may manage.
            var affected = user.UserRoles.Select(ur => ur.Role.Name).Concat(roles.Select(r => r.Name));

            if (!CanGrant(affected, isSuperAdmin))
            {
                return new UserResult(UserError.Forbidden);
            }

            foreach (var userRole in user.UserRoles.Where(ur => roles.All(r => r.Id != ur.RoleId)).ToList())
            {
                user.UserRoles.Remove(userRole);
            }

            foreach (var role in roles.Where(r => user.UserRoles.All(ur => ur.RoleId != r.Id)))
            {
                user.UserRoles.Add(new UserRole(Guid.NewGuid()) { UserId = user.Id, RoleId = role.Id, Role = role });
            }

            user.MarkAsModified();
            _userRepository.SaveChanges();

            return new UserResult(UserError.None, user.ToDto());
        }

        // Returns null if any of the names is not a real role.
        private List<Role>? FindRoles(List<string> names)
        {
            var allRoles = _roleRepository.GetRoles();
            var found = new List<Role>();

            foreach (var name in names.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                var role = allRoles.SingleOrDefault(r => string.Equals(r.Name, name, StringComparison.OrdinalIgnoreCase));

                if (role == null)
                {
                    return null;
                }

                found.Add(role);
            }

            return found;
        }

        // SuperAdmin comes only from configuration. Only a SuperAdmin manages Admins.
        private static bool CanGrant(IEnumerable<string> roleNames, bool isSuperAdmin)
        {
            return roleNames.All(name =>
                name != RoleNames.SuperAdmin && (name != RoleNames.Admin || isSuperAdmin));
        }
    }
}
