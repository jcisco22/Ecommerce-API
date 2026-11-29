using System.ComponentModel.DataAnnotations;

namespace EcommerceAPI.DTO_s
{
    public class CreateCategoryDto
    {
        [Required]
        public string Name { get; set; }
    }
}
