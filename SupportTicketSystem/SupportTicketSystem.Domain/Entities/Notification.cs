namespace SupportTicketSystem.Domain.Entities
{
    public abstract class Notification : BaseEntity
    {
        private Guid _userId;
        private Guid _ticketId;
        private bool _isRead;

        protected Notification() : base(Guid.NewGuid())
        {
        }

        public Guid UserId
        {
            get { return _userId; }
            set { _userId = value; }
        }

        public Guid TicketId
        {
            get { return _ticketId; }
            set { _ticketId = value; }
        }

        public bool IsRead
        {
            get { return _isRead; }
            set { _isRead = value; }
        }

        // Navigation Properties
        public User User { get; set; } = null!;
        public Ticket Ticket { get; set; } = null!;

        public abstract string GetMessage();
    }
}
