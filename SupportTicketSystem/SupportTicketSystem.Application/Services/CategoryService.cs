using SupportTicketSystem.Application.Dtos;
using SupportTicketSystem.Application.Interfaces.iRepo;
using SupportTicketSystem.Application.Interfaces.iServices;
using SupportTicketSystem.Application.Mappings;

namespace SupportTicketSystem.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public List<CategoryDto> GetCategories()
        {
            return _categoryRepository.GetCategories()
                .OrderBy(c => c.Name)
                .Select(c => c.ToDto())
                .ToList();
        }
    }
}
