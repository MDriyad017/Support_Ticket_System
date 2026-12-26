namespace SupportTicketSystem.Domain.Entities
{
    public sealed class AgentReplyNotification : Notification
    {
        public override string GetMessage()
        {
            return "A support agent replied to your ticket.";
        }
    }
}
