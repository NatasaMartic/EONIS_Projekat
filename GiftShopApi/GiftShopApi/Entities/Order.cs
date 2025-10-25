using System.ComponentModel.DataAnnotations.Schema;

namespace GiftShopApi.Entities
{
    public class Order
    {
        public int Id { get; set; }

        public int KorisnikId { get; set; }
        public User Korisnik { get; set; } // Navigaciono svojstvo

        public DateTime DatumKreiranja { get; set; } = DateTime.UtcNow;

        public string Status { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UkupnaCena { get; set; }

        public string StripePaymentIntentId { get; set; }

        // Veza "jedan-prema-više" sa stavkama porudžbine
        public ICollection<OrderItem> StavkePorudzbine { get; set; } = new List<OrderItem>();
    }
}