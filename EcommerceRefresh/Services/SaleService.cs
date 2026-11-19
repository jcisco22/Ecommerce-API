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
        Task<Sale> CreateAsync(Sale sale);    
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
            return await _context.Sales.ToListAsync();
        }

        public async Task<Sale?> GetByIdAsync(int id)
        {
            var sale = await _context.Sales.FindAsync(id);

            return sale;
        }

        public async Task<Sale> CreateAsync(Sale sale)
        {
            var createdSale = await _context.AddAsync(sale);

            await _context.SaveChangesAsync();

            return createdSale.Entity;
        }

    }
}
