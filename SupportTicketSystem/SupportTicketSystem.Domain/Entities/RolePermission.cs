namespace SupportTicketSystem.Domain.Entities
{
    public class RolePermission : BaseEntity
    {
        public RolePermission(Guid id) : base(id)
        {
        }

        public Guid RoleId { get; set; }
        public Guid PermissionId { get; set; }

        // Navigation Properties
        public Role Role { get; set; } = null!;
        public Permission Permission { get; set; } = null!;
    }
}
