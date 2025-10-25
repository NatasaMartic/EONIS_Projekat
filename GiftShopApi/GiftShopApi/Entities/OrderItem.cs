using System.ComponentModel.DataAnnotations.Schema;

namespace GiftShopApi.Entities
{
    public class OrderItem
    {
        public int Id { get; set; }

        public int ProizvodId { get; set; }
        public Product Proizvod { get; set; } // Navigaciono svojstvo

        public int Kolicina { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CenaPoKomadu { get; set; }

        public int PorudzbinaId { get; set; }
    }
}