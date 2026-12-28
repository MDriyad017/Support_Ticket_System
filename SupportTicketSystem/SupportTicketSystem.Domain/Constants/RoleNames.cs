using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketSystem.Domain.Constants
{
    public class RoleNames
    {
        // The claim name we use for roles inside the JWT.
        public const string ClaimType = "role";

        public const string SuperAdmin = "SuperAdmin";
        public const string Admin = "Admin";
        public const string SupportAgent = "SupportAgent";
        public const string Customer = "Customer";
    }

    public static class PermissionNames
    {
        // The claim name we use for permissions inside the JWT.
        public const string ClaimType = "permission";

        public const string UsersRead = "users.read";
        public const string UsersManage = "users.manage";
        public const string RolesManage = "roles.manage";
        public const string TicketsReadAll = "tickets.read.all";

        // Every permission the API checks. Program.cs registers one rule per entry.
        public static readonly string[] All = { UsersRead, UsersManage, RolesManage, TicketsReadAll };
    }
}
