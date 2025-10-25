using GiftShopApi.DTOs;
using GiftShopApi.Entities;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace GiftShopApi.Services.Interfaces
{
    public interface ICartService
    {
        Task<ShoppingCartDto> GetUserCartAsync(int userId);
        Task<ShoppingCartDto> AddItemToCartAsync(int userId, int productId, int quantity);
        Task<ShoppingCartDto> UpdateCartItemQuantityAsync(int userId, int productId, int newQuantity);
        Task<ShoppingCartDto> RemoveItemFromCartAsync(int userId, int productId);
        Task<bool> ClearCartAsync(int userId);
        Task<Cart> GetCartEntityAsync(int userId); // Metoda za dobijanje entiteta korpe, korisna za OrderService
    }
}