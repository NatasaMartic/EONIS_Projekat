namespace GiftShopApi.DTOs
{
    public class ShoppingCartDto
    {
        public string UserId { get; set; } // ID korisnika, može biti null za anonimne korisnike
        public List<CartItemDto> Items { get; set; } = new List<CartItemDto>();

        public decimal TotalPrice => Items.Sum(item => item.Price * item.Quantity);
    }
}