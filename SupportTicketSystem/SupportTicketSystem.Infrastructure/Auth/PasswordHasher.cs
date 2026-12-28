using Microsoft.AspNetCore.Identity;
using SupportTicketSystem.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketSystem.Infrastructure.Auth
{
    public class PasswordHasher : IPasswordHasher
    {
        // The default Identity hasher does not use the user object.
        private readonly PasswordHasher<object> _passwordHasher = new PasswordHasher<object>();
        private static readonly object User = new object();

        public string Hash(string password)
        {
            return _passwordHasher.HashPassword(User, password);
        }

        public bool VerifyPassword(string passwordHash, string password)
        {
            var result = _passwordHasher.VerifyHashedPassword(User, passwordHash, password);

            return result != PasswordVerificationResult.Failed;
        }
    }
}
