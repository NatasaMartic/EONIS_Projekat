using GiftShopApi.DTOs;
using GiftShopApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization; // Za autorizaciju
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims; // Za dobijanje User ID-a
using System.Threading.Tasks;
using System;

namespace GiftShopApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Svi endpointi korpe zahtevaju prijavljenog korisnika
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        // Pomoćna metoda za dobijanje User ID-a iz JWT tokena
        private int GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
            {
                // Ovo ne bi trebalo da se desi jer je kontroler Authorize-ovan,
                // ali je dobra praksa da se proveri
                throw new UnauthorizedAccessException("User ID not found in token.");
            }
            return int.Parse(userIdClaim);
        }

        // GET: api/Cart (dobijanje korpe prijavljenog korisnika)
        [HttpGet]
        public async Task<ActionResult<ShoppingCartDto>> GetCart()
        {
            var userId = GetUserId();
            var cart = await _cartService.GetUserCartAsync(userId);
            return Ok(cart);
        }

        // POST: api/Cart/addItem (dodavanje proizvoda u korpu)
        [HttpPost("addItem")]
        public async Task<ActionResult<ShoppingCartDto>> AddItem([FromBody] CartItemDto itemDto)
        {
            var userId = GetUserId();
            try
            {
                var updatedCart = await _cartService.AddItemToCartAsync(userId, itemDto.ProductId, itemDto.Quantity);
                return Ok(updatedCart);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/Cart/updateItem (ažuriranje količine proizvoda u korpi)
        [HttpPut("updateItem")]
        public async Task<ActionResult<ShoppingCartDto>> UpdateItem([FromBody] CartItemDto itemDto)
        {
            var userId = GetUserId();
            try
            {
                var updatedCart = await _cartService.UpdateCartItemQuantityAsync(userId, itemDto.ProductId, itemDto.Quantity);
                return Ok(updatedCart);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE: api/Cart/removeItem/{productId} (uklanjanje proizvoda iz korpe)
        [HttpDelete("removeItem/{productId}")]
        public async Task<ActionResult<ShoppingCartDto>> RemoveItem(int productId)
        {
            var userId = GetUserId();
            try
            {
                var updatedCart = await _cartService.RemoveItemFromCartAsync(userId, productId);
                return Ok(updatedCart);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE: api/Cart/clear (čišćenje cele korpe)
        [HttpDelete("clear")]
        public async Task<IActionResult> ClearCart()
        {
            var userId = GetUserId();
            var cleared = await _cartService.ClearCartAsync(userId);
            if (!cleared)
            {
                return NotFound(new { message = "Korpa nije pronađena ili je već prazna." });
            }
            return NoContent();
        }
    }
}