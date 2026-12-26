namespace SupportTicketSystem.Domain.Entities
{
    public class TicketRating : BaseEntity
    {
        private Guid _ticketId;
        private Guid _customerId;
        private int _score;
        private string? _feedback;

        public TicketRating() : base(Guid.NewGuid())
        {
        }

        public Guid TicketId
        {
            get { return _ticketId; }
            set { _ticketId = value; }
        }

        public Guid CustomerId
        {
            get { return _customerId; }
            set { _customerId = value; }
        }

        public int Score
        {
            get { return _score; }
            set { _score = value; }
        }

        public string? Feedback
        {
            get { return _feedback; }
            set { _feedback = value; }
        }

        // Navigation Properties
        public Ticket Ticket { get; set; } = null!;
        public User Customer { get; set; } = null!;

        public const int MinScore = 1;
        public const int MaxScore = 5;
    }
}
