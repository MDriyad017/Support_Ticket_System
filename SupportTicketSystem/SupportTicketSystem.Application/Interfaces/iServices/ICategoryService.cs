using SupportTicketSystem.Application.Dtos;

namespace SupportTicketSystem.Application.Interfaces.iServices
{
    public interface ICategoryService
    {
        List<CategoryDto> GetCategories();
    }
}
