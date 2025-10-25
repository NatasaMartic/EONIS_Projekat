using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GiftShopApi.Entities
{
    public class Cart
    {
        public int Id { get; set; } // Primarni ključ za korpu

        [Required]
        public int KorisnikId { get; set; }
        public User Korisnik { get; set; } // Navigaciono svojstvo ka korisniku

        public DateTime DatumKreiranja { get; set; } = DateTime.UtcNow;
        public DateTime DatumPoslednjeIzmene { get; set; } = DateTime.UtcNow;

        public ICollection<CartItem> StavkeKorpe { get; set; } = new List<CartItem>();

        [NotMapped] // Ova svojstva ne treba da budu mapirana u bazu
        public decimal UkupnaCena => StavkeKorpe.Sum(item => item.CenaPoKomadu * item.Kolicina);
    }
}