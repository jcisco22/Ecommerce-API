using System.ComponentModel.DataAnnotations;

namespace EcommerceRefresh.DTO_s
{
    public class UpdateProductDto
    {
        public string ProductName { get; set; }
        public int CategoryId { get; set; }
        public int price { get; set; }
    }
}
