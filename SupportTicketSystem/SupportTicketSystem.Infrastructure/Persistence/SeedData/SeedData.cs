using SupportTicketSystem.Domain.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketSystem.Infrastructure.Persistence.SeedData
{
    public static class SeedData
    {
        private static readonly DateTime SeedCreatedAt = new DateTime(2026, 12, 26, 0, 0, 0, DateTimeKind.Utc);

        // Roles
        public static readonly Guid SuperAdminRoleId = new Guid("5b0f6a10-6c1e-4d3a-9a51-0d6f3c2a1001");
        public static readonly Guid AdminRoleId = new Guid("5b0f6a10-6c1e-4d3a-9a51-0d6f3c2a1002");
        public static readonly Guid SupportAgentRoleId = new Guid("5b0f6a10-6c1e-4d3a-9a51-0d6f3c2a1003");
        public static readonly Guid CustomerRoleId = new Guid("5b0f6a10-6c1e-4d3a-9a51-0d6f3c2a1004");

        // Permissions
        public static readonly Guid UsersReadPermissionId = new Guid("7c2d9e40-1b7a-4f0c-8b62-4a9e5d3b2001");
        public static readonly Guid UsersManagePermissionId = new Guid("7c2d9e40-1b7a-4f0c-8b62-4a9e5d3b2002");
        public static readonly Guid RolesManagePermissionId = new Guid("7c2d9e40-1b7a-4f0c-8b62-4a9e5d3b2003");
        public static readonly Guid TicketsReadAllPermissionId = new Guid("7c2d9e40-1b7a-4f0c-8b62-4a9e5d3b2004");

        public static object[] Roles()
        {
            return new object[]
            {
                new { Id = SuperAdminRoleId, Name = RoleNames.SuperAdmin, CreatedAt = SeedCreatedAt },
                new { Id = AdminRoleId, Name = RoleNames.Admin, CreatedAt = SeedCreatedAt },
                new { Id = SupportAgentRoleId, Name = RoleNames.SupportAgent, CreatedAt = SeedCreatedAt },
                new { Id = CustomerRoleId, Name = RoleNames.Customer, CreatedAt = SeedCreatedAt },
            };
        }

        public static object[] Permissions()
        {
            return new object[]
            {
                new { Id = UsersReadPermissionId, Name = PermissionNames.UsersRead, CreatedAt = SeedCreatedAt },
                new { Id = UsersManagePermissionId, Name = PermissionNames.UsersManage, CreatedAt = SeedCreatedAt },
                new { Id = RolesManagePermissionId, Name = PermissionNames.RolesManage, CreatedAt = SeedCreatedAt },
                new { Id = TicketsReadAllPermissionId, Name = PermissionNames.TicketsReadAll, CreatedAt = SeedCreatedAt },
            };
        }

        // SuperAdmin needs no rows: the authorization policies always let it pass.
        public static object[] RolePermissions()
        {
            return new object[]
            {
                new { Id = new Guid("9e4a1c70-2d8b-4e15-a3f4-6b0c7d8e3001"), RoleId = AdminRoleId, PermissionId = UsersReadPermissionId, CreatedAt = SeedCreatedAt },
                new { Id = new Guid("9e4a1c70-2d8b-4e15-a3f4-6b0c7d8e3002"), RoleId = AdminRoleId, PermissionId = UsersManagePermissionId, CreatedAt = SeedCreatedAt },
                new { Id = new Guid("9e4a1c70-2d8b-4e15-a3f4-6b0c7d8e3003"), RoleId = AdminRoleId, PermissionId = RolesManagePermissionId, CreatedAt = SeedCreatedAt },
                new { Id = new Guid("9e4a1c70-2d8b-4e15-a3f4-6b0c7d8e3004"), RoleId = AdminRoleId, PermissionId = TicketsReadAllPermissionId, CreatedAt = SeedCreatedAt },
            };
        }

        public static object[] Categories()
        {
            return new object[]
            {
                new { Id = new Guid("2a7f4b90-8c3d-4a61-b5e2-1f9d6c0a4001"), Name = "Account", CreatedAt = SeedCreatedAt },
                new { Id = new Guid("2a7f4b90-8c3d-4a61-b5e2-1f9d6c0a4002"), Name = "General", CreatedAt = SeedCreatedAt },
                new { Id = new Guid("2a7f4b90-8c3d-4a61-b5e2-1f9d6c0a4003"), Name = "Payment", CreatedAt = SeedCreatedAt },
                new { Id = new Guid("2a7f4b90-8c3d-4a61-b5e2-1f9d6c0a4004"), Name = "Technical", CreatedAt = SeedCreatedAt },
            };
        }
    }
}
