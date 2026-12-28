using SupportTicketSystem.Application.Dtos;
using SupportTicketSystem.Application.Interfaces;
using SupportTicketSystem.Application.Interfaces.iRepo;
using SupportTicketSystem.Application.Interfaces.iServices;
using SupportTicketSystem.Application.Mappings;
using SupportTicketSystem.Domain.Constants;
using SupportTicketSystem.Domain.Entities;

namespace SupportTicketSystem.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;

        public AuthService(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            ITokenService tokenService)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }

        public AuthResponseDto? Login(LoginDto loginDto)
        {
            var user = _userRepository.GetUserByEmail(loginDto.Email);

            // Same answer for an unknown email and a wrong password.
            if (user == null || !_passwordHasher.VerifyPassword(user.PasswordHash, loginDto.Password))
            {
                return null;
            }

            var userDto = user.ToDto();
            var (token, expiryTime) = _tokenService.GetToken(userDto, GetPermissions(user));

            return new AuthResponseDto
            {
                AccessToken = token,
                ExpiryAt = expiryTime,
                User = userDto
            };
        }

        private static List<string> GetPermissions(User user)
        {
            // The super admin always has every permission, even ones added later.
            if (user.UserRoles.Any(ur => ur.Role.Name == RoleNames.SuperAdmin))
            {
                return PermissionNames.All.ToList();
            }

            return user.UserRoles
                .SelectMany(ur => ur.Role.RolePermissions)
                .Select(rp => rp.Permission.Name)
                .Distinct()
                .ToList();
        }
    }
}
