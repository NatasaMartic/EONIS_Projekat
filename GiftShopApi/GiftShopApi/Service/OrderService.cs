using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using GiftShopApi.Data;
using GiftShopApi.DTOs;
using GiftShopApi.Entities;
using GiftShopApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Stripe;
using System.Linq;
using System.Collections.Generic;


namespace GiftShopApi.Services
{
    public class OrderService : IOrderService
    {
        private readonly StoreContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;

        public OrderService(StoreContext context, IMapper mapper, IConfiguration config)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
        }

        // 1) Kreiraj PaymentIntent + Order u statusu "Pending"
        public async Task<CheckoutResponseDto> CreateCheckoutAsync(int userId, string currency = "eur")
        {
            // Učitaj korisnikovu korpu sa proizvodima
            var cart = await _context.Carts
                .Include(c => c.StavkeKorpe)
                    .ThenInclude(ci => ci.Proizvod)
                .FirstOrDefaultAsync(c => c.KorisnikId == userId);

            if (cart == null || !cart.StavkeKorpe.Any())
                throw new ArgumentException("Korpa je prazna.");

            // Validacija zaliha
            foreach (var ci in cart.StavkeKorpe)
            {
                if (ci.Proizvod == null)
                    throw new ArgumentException("Proizvod nije pronađen.");

                if (ci.Kolicina > ci.Proizvod.KolicinaNaStanju)
                    throw new ArgumentException($"Nema dovoljno zaliha za '{ci.Proizvod.Naziv}'. Dostupno: {ci.Proizvod.KolicinaNaStanju}.");
            }

            // Izračunaj iznos (u centima)
            var amountInCents = (long)Math.Round(cart.StavkeKorpe.Sum(i => i.CenaPoKomadu * i.Kolicina) * 100m);

            // Stripe PaymentIntent
            var paymentIntentService = new PaymentIntentService();
            var paymentIntent = await paymentIntentService.CreateAsync(new PaymentIntentCreateOptions
            {
                Amount = amountInCents,
                Currency = currency,
                AutomaticPaymentMethods = new PaymentIntentAutomaticPaymentMethodsOptions { Enabled = true },
                Metadata = new Dictionary<string, string>
                {
                    { "userId", userId.ToString() }
                }
            });

            // Upisi Order (Pending) + OrderItem-e (snapshoot cene)
            var order = new Order
            {
                KorisnikId = userId,
                DatumKreiranja = DateTime.UtcNow,
                Status = "Pending",
                UkupnaCena = cart.StavkeKorpe.Sum(i => i.CenaPoKomadu * i.Kolicina),
                StripePaymentIntentId = paymentIntent.Id,
                StavkePorudzbine = cart.StavkeKorpe.Select(i => new OrderItem
                {
                    ProizvodId = i.ProizvodId,
                    Kolicina = i.Kolicina,
                    CenaPoKomadu = i.CenaPoKomadu,
                    PorudzbinaId = 0 // EF postavlja
                }).ToList()
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return new CheckoutResponseDto
            {
                OrderId = order.Id,
                ClientSecret = paymentIntent.ClientSecret,
                AmountInCents = amountInCents,
                Currency = currency
            };
        }

        // 2) Stripe webhook: success → smanji zalihe + status Paid
        public async Task HandlePaymentSucceededAsync(string paymentIntentId)
        {
            // U jednoj transakciji da ne bi ostalo "napola"
            using var tx = await _context.Database.BeginTransactionAsync();

            var order = await _context.Orders
                .Include(o => o.StavkePorudzbine)
                    .ThenInclude(oi => oi.Proizvod)
                .FirstOrDefaultAsync(o => o.StripePaymentIntentId == paymentIntentId);

            if (order == null) return; // nema šta

            if (order.Status == "Paid")
            {
                await tx.CommitAsync();
                return;
            }

            // Proveri zalihe još jednom (race uslovi)
            foreach (var item in order.StavkePorudzbine)
            {
                if (item.Proizvod.KolicinaNaStanju < item.Kolicina)
                    throw new InvalidOperationException($"Zalihe nisu dovoljne za '{item.Proizvod.Naziv}'.");
            }

            // Smanji zalihe
            foreach (var item in order.StavkePorudzbine)
            {
                item.Proizvod.KolicinaNaStanju -= item.Kolicina;
                // EF Core će baciti DbUpdateConcurrencyException ako se RowVersion promenio
            }

            order.Status = "Paid";
            await _context.SaveChangesAsync();
            await tx.CommitAsync();

            // Opcionalno: obriši korpu korisnika nakon uspešne uplate
            var cart = await _context.Carts.FirstOrDefaultAsync(c => c.KorisnikId == order.KorisnikId);
            if (cart != null)
            {
                _context.Carts.Remove(cart);
                await _context.SaveChangesAsync();
            }
        }

        // 3) Stripe webhook: failure/cancel → markiraj kao Failed
        public async Task HandlePaymentFailedAsync(string paymentIntentId)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.StripePaymentIntentId == paymentIntentId);
            if (order == null) return;

            if (order.Status is "Paid" or "Failed") return;

            order.Status = "Failed";
            await _context.SaveChangesAsync();
        }

        public async Task<OrderOutDto> GetOrderAsync(int id, int userId)
        {
            var order = await _context.Orders
                .Include(o => o.StavkePorudzbine)
                    .ThenInclude(oi => oi.Proizvod)
                .FirstOrDefaultAsync(o => o.Id == id && o.KorisnikId == userId);

            if (order == null) return null;
            return _mapper.Map<OrderOutDto>(order);
        }

        public async Task<IEnumerable<OrderOutDto>> GetMyOrdersAsync(int userId)
        {
            var orders = await _context.Orders
                .Include(o => o.StavkePorudzbine)
                    .ThenInclude(oi => oi.Proizvod)
                .Where(o => o.KorisnikId == userId)
                .OrderByDescending(o => o.DatumKreiranja)
                .ToListAsync();



            return orders.Select(_mapper.Map<OrderOutDto>);
        }

        public async Task<IEnumerable<OrderOutDto>> AdminGetAllAsync()
        {
            var orders = await _context.Orders
                .Include(o => o.StavkePorudzbine)
                    .ThenInclude(oi => oi.Proizvod)
                .OrderByDescending(o => o.DatumKreiranja)
                .ToListAsync();

            return orders.Select(_mapper.Map<OrderOutDto>);
        }

        public async Task<bool> AdminUpdateStatusAsync(int orderId, string newStatus)
        {
            var allowed = new[] { "Pending", "Paid", "Failed", "Canceled", "Shipped" };
            if (!allowed.Contains(newStatus)) return false;

            var order = await _context.Orders.FindAsync(orderId);
            if (order == null) return false;

            // Jednostavna pravila tranzicije (po potrebi pooštri)
            if (order.Status == "Pending" && (newStatus == "Canceled" || newStatus == "Failed"))
            {
                order.Status = newStatus;
            }
            else if (order.Status == "Paid" && (newStatus == "Shipped" || newStatus == "Canceled"))
            {
                order.Status = newStatus;
            }
            else if (order.Status == newStatus)
            {
                return true; // nema promene, ali je “validno”
            }
            else
            {
                return false; // nedozvoljena tranzicija
            }

            await _context.SaveChangesAsync();
            return true;
        }

    }
}
