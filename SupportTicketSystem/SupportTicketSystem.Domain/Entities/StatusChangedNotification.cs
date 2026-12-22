using SupportTicketSystem.Domain.Enums;

namespace SupportTicketSystem.Domain.Entities
{
    public sealed class StatusChangedNotification : Notification
    {
        public TicketStatus NewStatus { get; set; }

        public override string GetMessage()
        {
            return $"The status of your ticket changed to {NewStatus}.";
        }
    }
}
