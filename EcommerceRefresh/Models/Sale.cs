namespace EcommerceRefresh.Models
{
    public class Sale
    {
        public int SaleId { get; set; }
        public DateOnly Date { get; set; }
        public List<SaleProduct> SaleProducts { get; set; } = new();
    }
}

