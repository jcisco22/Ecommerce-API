using EcommerceRefresh.Data;
using EcommerceRefresh.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceRefresh.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable <Category?>> GetAllAsync();
        Task<Category?> GetByIdAsync(int id);
        Task<Category> CreateAsync(Category category);
        Task<Category?> DeleteAsync();
        Task<Category?> UpdateAsync(Category category);
    }

    public class CategoryService : ICategoryService
    {
        private readonly EcommerceDbContext _context;

        public CategoryService(EcommerceDbContext categoryService)
        {
            _context = categoryService;
        }

        public async Task<IEnumerable<Category?>> GetAllAsync()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task<Category> CreateAsync(Category category)
        {
            var create = await _context.Categories.AddAsync(category);

            await _context.SaveChangesAsync();

            return create.Entity;
        }

        public async Task<Category?> UpdateAsync(int id, Category category)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
            {
                return null;
            }
            category.Name = 

            await _context.SaveChangesAsync();

            return category;
        }

    }
}
