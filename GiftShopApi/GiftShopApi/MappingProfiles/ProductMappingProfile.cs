using AutoMapper;
using GiftShopApi.DTOs;
using GiftShopApi.Entities;

namespace GiftShopApi.MappingProfiles
{
    public class ProductMappingProfile : Profile // Ili GeneralMappingProfile
    {
        public ProductMappingProfile()
        {
            // Mappings za Product
            CreateMap<Product, ProductDto>().ReverseMap();
            CreateMap<CreateProductDto, Product>();
            CreateMap<UpdateProductDto, Product>();

            // Mappings za Cart i CartItem
            CreateMap<Cart, ShoppingCartDto>()
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.StavkeKorpe));
            CreateMap<CartItem, CartItemDto>()
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProizvodId))
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Proizvod.Naziv))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Proizvod.Cena))
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.Proizvod.SlikaUrl));

            // --- Dodato za User ---
            CreateMap<User, UserDto>(); // Mapiranje User entiteta u UserDto
                                        // --- Kraj dodataka za User ---

            CreateMap<OrderItem, OrderItemOutDto>()
                .ForMember(d => d.ProductId, m => m.MapFrom(s => s.ProizvodId))
                .ForMember(d => d.Naziv, m => m.MapFrom(s => s.Proizvod.Naziv))
                .ForMember(d => d.SlikaUrl, m => m.MapFrom(s => s.Proizvod.SlikaUrl));

            CreateMap<Order, OrderOutDto>()
                .ForMember(d => d.Stavke, m => m.MapFrom(s => s.StavkePorudzbine));

        }
    }
}