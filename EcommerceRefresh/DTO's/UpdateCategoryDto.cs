using System.ComponentModel.DataAnnotations;

namespace EcommerceRefresh.DTO_s
{
    public class UpdateCategoryDto
    {
        [Required]
        public string Name { get; set; }
    }
}
