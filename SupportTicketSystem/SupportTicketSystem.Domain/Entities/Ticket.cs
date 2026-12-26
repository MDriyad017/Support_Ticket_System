using SupportTicketSystem.Domain.Enums;

namespace SupportTicketSystem.Domain.Entities
{
    public class Ticket : BaseEntity
    {
        private Guid _customerId;
        private Guid? _assignedAgentId;
        private Guid _categoryId;
        private string _title = string.Empty;
        private string _description = string.Empty;
        private TicketStatus _status = TicketStatus.Open;
        private TicketPriority _priority = TicketPriority.Medium;
        private DateTime? _resolvedAt;
        private DateTime? _closedAt;
        private DateTime? _cancelledAt;

        public Ticket() : base(Guid.NewGuid())
        {
        }

        public Guid CustomerId
        {
            get { return _customerId; }
            set { _customerId = value; }
        }

        public Guid? AssignedAgentId
        {
            get { return _assignedAgentId; }
            set { _assignedAgentId = value; }
        }

        public Guid CategoryId
        {
            get { return _categoryId; }
            set { _categoryId = value; }
        }

        public string Title
        {
            get { return _title; }
            set { _title = value; }
        }

        public string Description
        {
            get { return _description; }
            set { _description = value; }
        }

        public TicketStatus Status
        {
            get { return _status; }
            set { _status = value; }
        }

        public TicketPriority Priority
        {
            get { return _priority; }
            set { _priority = value; }
        }

        public DateTime? ResolvedAt
        {
            get { return _resolvedAt; }
            set { _resolvedAt = value; }
        }

        public DateTime? ClosedAt
        {
            get { return _closedAt; }
            set { _closedAt = value; }
        }

        public DateTime? CancelledAt
        {
            get { return _cancelledAt; }
            set { _cancelledAt = value; }
        }

        // Navigation Properties
        public User Customer { get; set; } = null!;
        public User? AssignedAgent { get; set; }
        public Category Category { get; set; } = null!;
        public ICollection<TicketReply> Replies { get; set; } = new List<TicketReply>();
        public ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();
        public ICollection<TicketAssignment> Assignments { get; set; } = new List<TicketAssignment>();
        public TicketRating? Rating { get; set; }

        // A customer can cancel only while the ticket is not yet resolved.
        public bool CanBeCancelled()
        {
            return Status == TicketStatus.Open || Status == TicketStatus.InProgress;
        }

        // A rating is allowed once, after the ticket has been resolved.
        public bool CanBeRated()
        {
            return ResolvedAt != null && CancelledAt == null && Rating == null;
        }
    }
}
