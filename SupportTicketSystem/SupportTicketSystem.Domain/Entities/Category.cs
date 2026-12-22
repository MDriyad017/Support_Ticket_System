namespace SupportTicketSystem.Domain.Entities
{
    public class Category : BaseEntity
    {
        private string _name = string.Empty;
        private string? _description;

        public Category() : base(Guid.NewGuid())
        {
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public string? Description
        {
            get { return _description; }
            set { _description = value; }
        }
    }
}
