using System.ComponentModel.DataAnnotations;

namespace GiftShopApi.Entities
{
    public class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ime je obavezno.")]
        [MaxLength(50)]
        public string Ime { get; set; }

        [Required(ErrorMessage = "Prezime je obavezno.")]
        [MaxLength(50)]
        public string Prezime { get; set; }

        [Required(ErrorMessage = "Email je obavezan.")]
        [EmailAddress(ErrorMessage = "Email nije u ispravnom formatu.")]
        public string Email { get; set; }

        [Required]
        public string LozinkaHash { get; set; }

        [Required]
        public string Uloga { get; set; } // Npr. "Customer" ili "Admin"
    }
}