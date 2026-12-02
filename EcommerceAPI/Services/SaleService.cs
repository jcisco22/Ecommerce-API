using EcommerceAPI.Data;
using EcommerceAPI.DTO_s;
using EcommerceAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAPI.Services
{

    public interface ISaleService
    {
        Task<IEnumerable<Sale>> GetAllAsync(int page, int pageSize);
        Task<Sale?> GetByIdAsync(int id);
        Task<Sale?> CreateAsync(CreateSaleDto dto);
    }
    public class SaleService : ISaleService
    {

        private readonly EcommerceDbContext _context;

        public SaleService(EcommerceDbContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<Sale>> GetAllAsync(int page, int pageSize)
        {
            return await _context.Sales
                .IgnoreQueryFilters()
                .Include(s => s.SaleProducts)
                .ThenInclude(sp => sp.Product)
                .OrderBy(s => s.SaleId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<Sale?> GetByIdAsync(int id)
        {
            return await _context.Sales
                .IgnoreQueryFilters()
                .Include(s => s.SaleProducts)
                .ThenInclude(sp => sp.Product)
                .FirstOrDefaultAsync(s => s.SaleId == id);
        }

        public async Task<Sale?> CreateAsync(CreateSaleDto dto)
        {
            var ids = dto.Items.Select(item => item.ProductId).ToList(); //contains id ints

            if (ids.Count != ids.Distinct().Count()) return null; // if same productId listed twice reject the whole sale by returning null

            var products = await _context.Products                 //contains product entities
                .Where(p => ids.Contains(p.ProductId))
                .ToListAsync();

            if (products.Count != ids.Distinct().Count()) return null;   // validation check, an id doesn't exist

            var sale = new Sale
            {
                Date = DateOnly.FromDateTime(DateTime.UtcNow),
                SaleProducts = dto.Items.Select(item => new SaleProduct
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    PriceAtSale = products.First(p => p.ProductId == item.ProductId).Price
                }).ToList()
            };

            _context.Sales.Add(sale);
            await _context.SaveChangesAsync();
            return sale;
        }
    }
}
