using System.ComponentModel.DataAnnotations;

namespace EcommerceAPI.DTO_s
{
    public class UpdateProductDto
    {
        [Required]
        public string ProductName { get; set; }
        public int CategoryId { get; set; }
    }
}
