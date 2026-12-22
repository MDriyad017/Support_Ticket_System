namespace SupportTicketSystem.Domain.Entities
{
    public sealed class TicketAssignedNotification : Notification
    {
        public override string GetMessage()
        {
            return "A new ticket has been assigned to you.";
        }
    }
}
