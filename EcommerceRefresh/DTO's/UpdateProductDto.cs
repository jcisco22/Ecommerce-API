using System.ComponentModel.DataAnnotations;

namespace EcommerceRefresh.DTO_s
{
    public class UpdateProductDto
    {
        [Required]
        public string ProductName { get; set; }
        public int CategoryId { get; set; }
        public int price { get; set; }
    }
}
