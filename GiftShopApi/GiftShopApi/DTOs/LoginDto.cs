using System.ComponentModel.DataAnnotations;

namespace GiftShopApi.DTOs
{
    public class LoginDto
    {
        [Required(ErrorMessage = "Email je obavezan.")]
        [EmailAddress(ErrorMessage = "Email nije u ispravnom formatu.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Lozinka je obavezna.")]
        public string Lozinka { get; set; }
    }
}