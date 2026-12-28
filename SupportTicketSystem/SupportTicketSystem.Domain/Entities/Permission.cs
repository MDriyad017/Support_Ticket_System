namespace SupportTicketSystem.Domain.Entities
{
    public class Permission : BaseEntity
    {
        public Permission(Guid id) : base(id)
        {
        }

        public string Name { get; set; } = string.Empty;

        // Navigation Properties
        public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    }
}
