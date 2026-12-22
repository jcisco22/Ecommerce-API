using System.ComponentModel.DataAnnotations;

namespace EcommerceAPI.DTO_s
{
    public class RegisterDto
    {
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
