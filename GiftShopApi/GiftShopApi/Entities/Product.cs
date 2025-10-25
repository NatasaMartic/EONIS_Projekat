using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GiftShopApi.Entities
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public string Naziv { get; set; }

        public string Opis { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Cena { get; set; }

        [Timestamp]
        public byte[] RowVersion { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Količina ne može biti negativna.")]
        public int KolicinaNaStanju { get; set; }

        public string SlikaUrl { get; set; }
    }
}