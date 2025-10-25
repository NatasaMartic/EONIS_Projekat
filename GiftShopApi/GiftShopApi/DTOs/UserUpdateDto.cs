using System.ComponentModel.DataAnnotations;

namespace GiftShopApi.DTOs
{
    public class UserUpdateDto
    {
        [Required(ErrorMessage = "Ime je obavezno.")]
        [MaxLength(50)]
        public string Ime { get; set; }

        [Required(ErrorMessage = "Prezime je obavezno.")]
        [MaxLength(50)]
        public string Prezime { get; set; }

        [Required(ErrorMessage = "Email je obavezan.")]
        [EmailAddress(ErrorMessage = "Email nije u ispravnom formatu.")]
        public string Email { get; set; }

        // Lozinka se obično ažurira zasebno ili je opcionalna
        public string NewPassword { get; set; }
        public string ConfirmNewPassword { get; set; }
    }
}