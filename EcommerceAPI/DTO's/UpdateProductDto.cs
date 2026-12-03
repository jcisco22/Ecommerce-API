using System.ComponentModel.DataAnnotations;

namespace EcommerceAPI.DTO_s
{
    public class UpdateProductDto
    {
        [Required]
        public string ProductName { get; set; }
        
        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }
    }
}
