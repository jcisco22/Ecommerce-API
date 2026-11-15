using EcommerceRefresh.Models;

namespace EcommerceRefresh.DTO_s
{
    public class SaleDto
    {
        public int SaleId { get; set; }
        public DateOnly Date { get; set; }
        public List<SaleProductDto> Items { get; set; }
    }
    public class SaleProductDto
    {
        
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal PriceAtSale { get; set; }
    }
}
