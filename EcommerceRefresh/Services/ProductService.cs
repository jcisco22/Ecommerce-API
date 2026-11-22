using EcommerceRefresh.Data;
using EcommerceRefresh.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceRefresh.Services
{ 
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task<Product> CreateAsync(Product product);
        Task<Product> DeleteAsync(int id);
    }
    public class ProductService : IProductService
    {
        private readonly EcommerceDbContext _context;

        public ProductService(EcommerceDbContext context)
        {
            _context = context;
        }

        public async Task <IEnumerable<Product>> GetAllAsync()
        {
            
            return await _context.Products
                .Include(p => p.Category)
                .ToListAsync();

        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            
            return product;
        }

        public async Task<Product> CreateAsync(Product product)
        {
            var createProduct = await _context.Products.AddAsync(product);
            
            await _context.SaveChangesAsync();

            return createProduct.Entity;
           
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
