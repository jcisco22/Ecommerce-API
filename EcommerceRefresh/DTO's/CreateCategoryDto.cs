using System.ComponentModel.DataAnnotations;

namespace EcommerceRefresh.DTO_s
{
    public class CreateCategoryDto
    {
        [Required]
        public string Name { get; set; }
    }
}
