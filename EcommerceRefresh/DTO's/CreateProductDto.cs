using System.ComponentModel.DataAnnotations;

namespace EcommerceRefresh.DTO_s
{
    public class CreateProductDto
    {
        [Required]
        public string ProductName { get; set; }
        
        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }
        
        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }
    }
}
