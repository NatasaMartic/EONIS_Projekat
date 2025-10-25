using System;
using System.Collections.Generic;

namespace GiftShopApi.DTOs
{
    public class OrderItemOutDto
    {
        public int ProductId { get; set; }
        public string Naziv { get; set; }
        public int Kolicina { get; set; }
        public decimal CenaPoKomadu { get; set; }
        public string SlikaUrl { get; set; }
    }

    public class OrderOutDto
    {
        public int Id { get; set; }
        public DateTime DatumKreiranja { get; set; }
        public string Status { get; set; }      // Pending / Paid / Failed / Canceled
        public decimal UkupnaCena { get; set; }
        public string StripePaymentIntentId { get; set; }
        public List<OrderItemOutDto> Stavke { get; set; } = new();
    }

    public class CheckoutResponseDto
    {
        public int OrderId { get; set; }
        public string ClientSecret { get; set; }
        public long AmountInCents { get; set; }
        public string Currency { get; set; } = "eur";
    }
}
