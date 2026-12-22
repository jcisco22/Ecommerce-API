using System.ComponentModel.DataAnnotations;

namespace EcommerceAPI.DTO_s
{
    public class LoginDto
    {
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
