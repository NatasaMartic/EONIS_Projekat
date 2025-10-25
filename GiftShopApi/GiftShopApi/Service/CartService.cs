using AutoMapper;
using GiftShopApi.Data;
using GiftShopApi.DTOs;
using GiftShopApi.Entities;
using GiftShopApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace GiftShopApi.Services
{
    public class CartService : ICartService
    {
        private readonly StoreContext _context;
        private readonly IMapper _mapper;

        public CartService(StoreContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ShoppingCartDto> GetUserCartAsync(int userId)
        {
            var cart = await _context.Carts
                                     .Include(c => c.StavkeKorpe)
                                         .ThenInclude(ci => ci.Proizvod) // Učitaj proizvod zajedno sa stavkom korpe
                                     .FirstOrDefaultAsync(c => c.KorisnikId == userId);

            if (cart == null)
            {
                return new ShoppingCartDto { UserId = userId.ToString(), Items = new List<CartItemDto>() };
            }

            return _mapper.Map<ShoppingCartDto>(cart);
        }

        public async Task<ShoppingCartDto> AddItemToCartAsync(int userId, int productId, int quantity)
        {
            // Biznis logika 1: Nemogućnost dodavanja veće količine proizvoda nego što je dostupno
            var product = await _context.Products.FindAsync(productId);
            if (product == null)
            {
                throw new ArgumentException("Proizvod nije pronađen.");
            }
            if (product.KolicinaNaStanju < quantity)
            {
                throw new ArgumentException($"Nema dovoljno proizvoda '{product.Naziv}' na stanju. Dostupno: {product.KolicinaNaStanju}.");
            }

            var cart = await _context.Carts
                                     .Include(c => c.StavkeKorpe)
                                         .ThenInclude(ci => ci.Proizvod)
                                     .FirstOrDefaultAsync(c => c.KorisnikId == userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    KorisnikId = userId,
                    DatumKreiranja = DateTime.UtcNow,
                    DatumPoslednjeIzmene = DateTime.UtcNow
                };
                _context.Carts.Add(cart);
            }
            else
            {
                cart.DatumPoslednjeIzmene = DateTime.UtcNow;
            }

            var cartItem = cart.StavkeKorpe.FirstOrDefault(ci => ci.ProizvodId == productId);

            if (cartItem == null)
            {
                // Provera za inicijalno dodavanje
                if (product.KolicinaNaStanju < quantity)
                {
                    throw new ArgumentException($"Nema dovoljno proizvoda '{product.Naziv}' na stanju. Dostupno: {product.KolicinaNaStanju}.");
                }

                cartItem = new CartItem
                {
                    ProizvodId = productId,
                    Kolicina = quantity,
                    CenaPoKomadu = product.Cena // Sačuvaj trenutnu cenu
                };
                cart.StavkeKorpe.Add(cartItem);
            }
            else
            {
                // Provera za dodavanje na postojeću količinu
                if (product.KolicinaNaStanju < (cartItem.Kolicina + quantity))
                {
                    throw new ArgumentException($"Nema dovoljno proizvoda '{product.Naziv}' na stanju. Dostupno: {product.KolicinaNaStanju}. U korpi već imate: {cartItem.Kolicina}. Pokušavate dodati: {quantity}.");
                }
                cartItem.Kolicina += quantity;
            }

            await _context.SaveChangesAsync();
            return _mapper.Map<ShoppingCartDto>(cart);
        }

        public async Task<ShoppingCartDto> UpdateCartItemQuantityAsync(int userId, int productId, int newQuantity)
        {
            if (newQuantity <= 0)
            {
                return await RemoveItemFromCartAsync(userId, productId);
            }

            var product = await _context.Products.FindAsync(productId);
            if (product == null)
            {
                throw new ArgumentException("Proizvod nije pronađen.");
            }
            // Biznis logika 1: Provera dostupnosti prilikom ažuriranja
            if (product.KolicinaNaStanju < newQuantity)
            {
                throw new ArgumentException($"Nema dovoljno proizvoda '{product.Naziv}' na stanju. Dostupno: {product.KolicinaNaStanju}. Pokušavate postaviti: {newQuantity}.");
            }

            var cart = await _context.Carts
                                     .Include(c => c.StavkeKorpe)
                                         .ThenInclude(ci => ci.Proizvod)
                                     .FirstOrDefaultAsync(c => c.KorisnikId == userId);

            if (cart == null)
            {
                throw new ArgumentException("Korpa nije pronađena za datog korisnika.");
            }

            var cartItem = cart.StavkeKorpe.FirstOrDefault(ci => ci.ProizvodId == productId);
            if (cartItem == null)
            {
                throw new ArgumentException("Stavka korpe nije pronađena.");
            }

            cartItem.Kolicina = newQuantity;
            cart.DatumPoslednjeIzmene = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return _mapper.Map<ShoppingCartDto>(cart);
        }

        public async Task<ShoppingCartDto> RemoveItemFromCartAsync(int userId, int productId)
        {
            var cart = await _context.Carts
                                     .Include(c => c.StavkeKorpe)
                                         .ThenInclude(ci => ci.Proizvod)
                                     .FirstOrDefaultAsync(c => c.KorisnikId == userId);

            if (cart == null)
            {
                throw new ArgumentException("Korpa nije pronađena za datog korisnika.");
            }

            var cartItem = cart.StavkeKorpe.FirstOrDefault(ci => ci.ProizvodId == productId);
            if (cartItem == null)
            {
                return _mapper.Map<ShoppingCartDto>(cart); // Stavka već ne postoji, nema promene
            }

            cart.StavkeKorpe.Remove(cartItem);
            cart.DatumPoslednjeIzmene = DateTime.UtcNow;

            // Ako je korpa prazna, možemo je opcionalno obrisati
            if (!cart.StavkeKorpe.Any())
            {
                _context.Carts.Remove(cart);
            }

            await _context.SaveChangesAsync();
            return _mapper.Map<ShoppingCartDto>(cart);
        }

        public async Task<bool> ClearCartAsync(int userId)
        {
            var cart = await _context.Carts.FirstOrDefaultAsync(c => c.KorisnikId == userId);
            if (cart == null)
            {
                return false; // Korpa već ne postoji
            }

            _context.Carts.Remove(cart);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Cart> GetCartEntityAsync(int userId)
        {
            return await _context.Carts
                                 .Include(c => c.StavkeKorpe)
                                     .ThenInclude(ci => ci.Proizvod)
                                 .FirstOrDefaultAsync(c => c.KorisnikId == userId);
        }
    }
}