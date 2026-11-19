using System.ComponentModel.DataAnnotations;

namespace EcommerceRefresh.DTO_s
{
    public class CreateSaleDto
    {
        public List<SaleItemDto> Items { get; set; }
    }

    public class SaleItemDto
    {
        public int ProductId { get; set; }

        public int Quantity { get; set; }
    }


}

