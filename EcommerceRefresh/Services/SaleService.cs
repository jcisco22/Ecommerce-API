using EcommerceRefresh.Data;
using EcommerceRefresh.DTO_s;
using EcommerceRefresh.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceRefresh.Services
{

    public interface ISaleService
    {
        Task<IEnumerable<Sale>> GetAllAsync();
        Task<Sale?> GetByIdAsync(int id);
        Task<Sale?> CreateAsync(CreateSaleDto sale);    
    }
    public class SaleService : ISaleService
    {

        private readonly EcommerceDbContext _context;
        
        public SaleService(EcommerceDbContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<Sale>> GetAllAsync()
        {
            return await _context.Sales
                .Include(sp => sp.SaleProducts)
                .ThenInclude(sp => sp.Product)
                .ToListAsync();


        }

        public async Task<Sale?> GetByIdAsync(int id)
        {
            return await _context.Sales
                .Include(sp => sp.SaleProducts)
                .ThenInclude(sp => sp.Product)
                .FirstOrDefaultAsync(s => s.SaleId == id);
        }

        public async Task<Sale?> CreateAsync(CreateSaleDto dto)
        {
            var ids = dto.Items.Select(i => i.ProductId).ToList(); //contains id ints

            var products = await _context.Products                 //contains product entities
                .Where(p => ids.Contains(p.ProductId))
                .ToListAsync();

            if (products.Count != ids.Distinct().Count()) return null;   // validation check, an id doesn't exist

            var sale = new Sale
            {
                Date = DateTime.UtcNow,
                SaleProducts = dto.Items.Select(i => new SaleProduct
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    PriceAtSale = products.First(p => p.ProductId == i.ProductId).Price
                }).ToList()
            };

            _context.Sales.Add(sale);
            await _context.SaveChangesAsync();
            return sale;
        }

    }
}
