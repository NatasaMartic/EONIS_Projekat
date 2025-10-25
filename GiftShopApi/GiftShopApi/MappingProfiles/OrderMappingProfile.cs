using AutoMapper;
using GiftShopApi.DTOs;
using GiftShopApi.Entities;

namespace GiftShopApi.MappingProfiles
{
    public class OrderMappingProfile : Profile
    {
        public OrderMappingProfile()
        {
            CreateMap<OrderItem, OrderItemOutDto>()
                .ForMember(d => d.ProductId, m => m.MapFrom(s => s.ProizvodId))
                .ForMember(d => d.Naziv, m => m.MapFrom(s => s.Proizvod.Naziv))
                .ForMember(d => d.Kolicina, m => m.MapFrom(s => s.Kolicina))
                .ForMember(d => d.CenaPoKomadu, m => m.MapFrom(s => s.CenaPoKomadu))
                .ForMember(d => d.SlikaUrl, m => m.MapFrom(s => s.Proizvod.SlikaUrl));

            CreateMap<Order, OrderOutDto>()
                .ForMember(d => d.Stavke, m => m.MapFrom(s => s.StavkePorudzbine));
        }
    }
}
