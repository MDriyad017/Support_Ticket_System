namespace SupportTicketSystem.Application.Interfaces
{
    public interface IFileStorage
    {
        string Save(Stream content, string extension);
    }
}
