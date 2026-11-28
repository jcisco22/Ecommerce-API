using System.ComponentModel.DataAnnotations;

namespace EcommerceRefresh.DTO_s
{
    public class CreateSaleDto
    {
        [Required, MinLength(1)]
        public List<SaleItemDto> Items { get; set; }
    }

    public class SaleItemDto
    {
        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }


}

