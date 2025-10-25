using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using GiftShopApi.DTOs;
using GiftShopApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiftShopApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        public OrdersController(IOrderService orderService) => _orderService = orderService;

        private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        // POST api/orders/checkout
        [HttpPost("checkout")]
        public async Task<ActionResult<CheckoutResponseDto>> Checkout([FromQuery] string currency = "eur")
        {
            var userId = GetUserId();
            var resp = await _orderService.CreateCheckoutAsync(userId, currency);
            return Ok(resp);
        }

        // GET api/orders (admin)
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<OrderOutDto>>> GetAll()
        {
            var res = await _orderService.AdminGetAllAsync();
            return Ok(res);
        }

        // PUT api/orders/{id}/status?value=Shipped (admin)
        [HttpPut("{id:int}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(int id, [FromQuery] string value)
        {
            var ok = await _orderService.AdminUpdateStatusAsync(id, value);
            if (!ok) return BadRequest(new { message = "Nevalidna tranzicija ili status." });
            return NoContent();
        }


        // GET api/orders/my
        [HttpGet("my")]
        public async Task<ActionResult<IEnumerable<OrderOutDto>>> MyOrders()
        {
            var userId = GetUserId();
            var res = await _orderService.GetMyOrdersAsync(userId);
            return Ok(res);
        }

        // GET api/orders/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<OrderOutDto>> GetById(int id)
        {
            var userId = GetUserId();
            var order = await _orderService.GetOrderAsync(id, userId);
            if (order == null) return NotFound();
            return Ok(order);
        }
    }
}
