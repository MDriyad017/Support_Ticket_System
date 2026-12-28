using SupportTicketSystem.Application.Interfaces.iRepo;
using SupportTicketSystem.Domain.Entities;
using SupportTicketSystem.Infrastructure.Persistence;

namespace SupportTicketSystem.Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly SupportTicketDbContext _context;

        public CategoryRepository(SupportTicketDbContext context)
        {
            _context = context;
        }

        public Category? GetCategoryById(Guid id)
        {
            return _context.Categories.SingleOrDefault(c => c.Id == id);
        }

        public List<Category> GetCategories()
        {
            return _context.Categories.ToList();
        }
    }
}
