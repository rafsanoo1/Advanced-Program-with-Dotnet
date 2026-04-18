using System.ComponentModel.DataAnnotations;

namespace SITE.Models
{
    public class LoginModel
    {
        [Required ]
        [EmailAddress(ErrorMessage = "Invalid Email Address.")]
        public string Email { get; set; }
        [Required]
        public string Password {  get; set; }
    }
}
