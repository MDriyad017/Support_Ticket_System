namespace SupportTicketSystem.Domain.Entities
{
    public class TicketReply : BaseEntity
    {
        private Guid _ticketId;
        private Guid _userId;
        private string _message = string.Empty;

        public TicketReply() : base(Guid.NewGuid())
        {
        }

        public Guid TicketId
        {
            get { return _ticketId; }
            set { _ticketId = value; }
        }

        public Guid UserId
        {
            get { return _userId; }
            set { _userId = value; }
        }

        public string Message
        {
            get { return _message; }
            set { _message = value; }
        }

        // Navigation Properties
        public Ticket Ticket { get; set; } = null!;
        public User User { get; set; } = null!;
    }
}
