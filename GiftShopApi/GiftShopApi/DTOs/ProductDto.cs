using System.ComponentModel.DataAnnotations;

namespace GiftShopApi.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Naziv { get; set; }
        public string Opis { get; set; }
        public decimal Cena { get; set; }
        public int KolicinaNaStanju { get; set; }
        public string SlikaUrl { get; set; }
    }

    public class CreateProductDto
    {
        [Required(ErrorMessage = "Naziv je obavezan.")]
        [MaxLength(100, ErrorMessage = "Naziv može imati najviše 100 karaktera.")]
        public string Naziv { get; set; }

        public string Opis { get; set; }

        [Required(ErrorMessage = "Cena je obavezna.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Cena mora biti veća od nule.")]
        public decimal Cena { get; set; }

        [Required(ErrorMessage = "Količina na stanju je obavezna.")]
        [Range(0, int.MaxValue, ErrorMessage = "Količina ne može biti negativna.")]
        public int KolicinaNaStanju { get; set; }

        public string SlikaUrl { get; set; }
    }

    public class UpdateProductDto
    {
        [Required(ErrorMessage = "Naziv je obavezan.")]
        [MaxLength(100, ErrorMessage = "Naziv može imati najviše 100 karaktera.")]
        public string Naziv { get; set; }

        public string Opis { get; set; }

        [Required(ErrorMessage = "Cena je obavezna.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Cena mora biti veća od nule.")]
        public decimal Cena { get; set; }

        [Required(ErrorMessage = "Količina na stanju je obavezna.")]
        [Range(0, int.MaxValue, ErrorMessage = "Količina ne može biti negativna.")]
        public int KolicinaNaStanju { get; set; }

        public string SlikaUrl { get; set; }
    }
}