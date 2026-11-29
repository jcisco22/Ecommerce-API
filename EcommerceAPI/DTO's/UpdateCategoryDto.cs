using System.ComponentModel.DataAnnotations;

namespace EcommerceAPI.DTO_s
{
    public class UpdateCategoryDto
    {
        [Required]
        public string Name { get; set; }
    }
}
