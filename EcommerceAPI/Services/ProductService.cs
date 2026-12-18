using EcommerceAPI.Data;
using EcommerceAPI.DTO_s;
using EcommerceAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAPI.Services
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllAsync(int page, int pageSize);
        Task<Product?> GetByIdAsync(int id);
        Task<Product?> CreateAsync(Product product);
        Task<Product?> UpdateAsync(int id, UpdateProductDto dto);
        Task<bool> DeleteAsync(int id);
    }
    public class ProductService : IProductService
    {
        private readonly EcommerceDbContext _context;

        public ProductService(EcommerceDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetAllAsync(int page = 1, int pageSize = 10)

        {

            return await _context.Products
                .Include(p => p.Category)
                .OrderBy(p => p.ProductId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.ProductId == id);


            return product;
        }

        public async Task<Product?> CreateAsync(Product product)
        {

            var categoryExists = await _context.Categories.AnyAsync(c => c.CategoryId == product.CategoryId);
            // check if the entered categoryId exists in categories table, otherwise return null
            // if null, controller will return not found    

            if (!categoryExists)
            {
                return null;
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product;

        }

        public async Task<Product?> UpdateAsync(int id, UpdateProductDto dto)
        {
            var categoryExists = await _context.Categories.AnyAsync(c => c.CategoryId == dto.CategoryId);
            // check if the entered categoryId exists in categories table, otherwise return null
            // if null, controller will return not found

            if (!categoryExists)
            {
                return null;

            }
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
            {
                return null;
            }

            product.ProductName = dto.ProductName;
            product.CategoryId = dto.CategoryId;

            await _context.SaveChangesAsync();
            await _context.Entry(product).Reference(p => p.Category).LoadAsync();
            return product;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return false;
            }
            product.IsDeleted = true;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
