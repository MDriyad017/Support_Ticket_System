using SupportTicketSystem.Domain.Entities;

namespace SupportTicketSystem.Application.Interfaces.iRepo
{
    public interface ICategoryRepository
    {
        Category? GetCategoryById(Guid id);
        List<Category> GetCategories();
    }
}
