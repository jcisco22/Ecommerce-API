namespace EcommerceRefresh.Models
{
    public class SaleProduct
    {
        public int SaleProductId { get; set; } 

        public int SaleId { get; set; }
        public Sale Sale { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public int Quantity { get; set; }
        public decimal PriceAtSale { get; set; }
    }
}
