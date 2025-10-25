using System.ComponentModel.DataAnnotations;

namespace GiftShopApi.DTOs
{
    public class CartItemDto
    {
        [Required]
        public int ProductId { get; set; }

        public string ProductName { get; set; } // Opciono, za prikaz u korpi
        public decimal Price { get; set; } // Opciono, za prikaz u korpi
        public string ImageUrl { get; set; } // Opciono, za prikaz u korpi

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Količina mora biti najmanje 1.")]
        public int Quantity { get; set; }
    }
}