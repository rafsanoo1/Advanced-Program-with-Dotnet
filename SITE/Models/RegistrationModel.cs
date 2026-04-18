using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;
namespace SITE.Models
{
    public class RegistrationModel
    {
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid Email Address.")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Password is required.")]
        [PasswordPropertyText(true)]
        public string Password { get; set; }
        [Required]
        public String DATE_OF_BIRTH { get; set; }
    }
}
