using System.Collections.Generic;
using System.Threading.Tasks;
using GiftShopApi.DTOs;

namespace GiftShopApi.Services.Interfaces
{
    public interface IOrderService
    {
        Task<CheckoutResponseDto> CreateCheckoutAsync(int userId, string currency = "eur");
        Task HandlePaymentSucceededAsync(string paymentIntentId);
        Task HandlePaymentFailedAsync(string paymentIntentId);
        Task<OrderOutDto> GetOrderAsync(int id, int userId);
        Task<IEnumerable<OrderOutDto>> GetMyOrdersAsync(int userId);

        // ADMIN
        Task<IEnumerable<OrderOutDto>> AdminGetAllAsync();
        Task<bool> AdminUpdateStatusAsync(int orderId, string newStatus);
    }
}
