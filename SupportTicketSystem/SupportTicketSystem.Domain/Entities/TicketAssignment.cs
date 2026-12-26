using SupportTicketSystem.Domain.Enums;

namespace SupportTicketSystem.Domain.Entities
{
    public class TicketAssignment : BaseEntity
    {
        private Guid _ticketId;
        private Guid _agentId;
        private Guid _assignedById;
        private AssignmentStatus _status = AssignmentStatus.Pending;
        private DateTime? _respondedAt;

        public TicketAssignment() : base(Guid.NewGuid())
        {
        }

        public Guid TicketId
        {
            get { return _ticketId; }
            set { _ticketId = value; }
        }

        public Guid AgentId
        {
            get { return _agentId; }
            set { _agentId = value; }
        }

        public Guid AssignedById
        {
            get { return _assignedById; }
            set { _assignedById = value; }
        }

        public AssignmentStatus Status
        {
            get { return _status; }
            set { _status = value; }
        }

        public DateTime? RespondedAt
        {
            get { return _respondedAt; }
            set { _respondedAt = value; }
        }

        // Navigation Properties
        public Ticket Ticket { get; set; } = null!;
        public User Agent { get; set; } = null!;
        public User AssignedBy { get; set; } = null!;
    }
}
