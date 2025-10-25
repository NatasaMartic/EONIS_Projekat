using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace GiftShopApi.Entities
{
    public class CartItem
    {
        public int Id { get; set; } // Primarni ključ za stavku korpe

        [Required]
        public int KorpaId { get; set; }
        public Cart Korpa { get; set; } // Navigaciono svojstvo ka korpi

        [Required]
        public int ProizvodId { get; set; }
        public Product Proizvod { get; set; } // Navigaciono svojstvo ka proizvodu

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Količina mora biti najmanje 1.")]
        public int Kolicina { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CenaPoKomadu { get; set; } // Cena proizvoda u trenutku dodavanja u korpu
    }
}