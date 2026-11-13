using EcommerceRefresh.Data;
using EcommerceRefresh.DTO_s;
using EcommerceRefresh.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceRefresh.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable <Category?>> GetAllAsync();
        Task<Category?> GetByIdAsync(int id);
        Task<Category> CreateAsync(Category category);
        Task<Category?> UpdateAsync(int id, UpdateCategoryDto dto);
    }

    public class CategoryService : ICategoryService
    {
        private readonly EcommerceDbContext _context;

        public CategoryService(EcommerceDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category?>> GetAllAsync()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            var find = await _context.Categories.FindAsync(id);

            return find;
        }

        public async Task<Category> CreateAsync(Category category)
        {
            var create = await _context.Categories.AddAsync(category);

            await _context.SaveChangesAsync();

            return create.Entity;
        }

        public async Task<Category?> UpdateAsync(int id, UpdateCategoryDto dto)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
            {
                return null;
            }
            category.Name = dto.Name;

            await _context.SaveChangesAsync();

            return category;
        }

    }
}
