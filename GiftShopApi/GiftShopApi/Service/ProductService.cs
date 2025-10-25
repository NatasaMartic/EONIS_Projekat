using AutoMapper; // Bice nam potreban AutoMapper za mapiranje DTO-a u entitete i obrnuto
using GiftShopApi.Data;
using GiftShopApi.DTOs;
using GiftShopApi.Entities;
using GiftShopApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GiftShopApi.Services
{
    public class ProductService : IProductService
    {
        private readonly StoreContext _context;
        private readonly IMapper _mapper;

        public ProductService(StoreContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
            var products = await _context.Products.ToListAsync();
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<ProductDto> GetProductByIdAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            return _mapper.Map<ProductDto>(product);
        }

        public async Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto)
        {
            var product = _mapper.Map<Product>(createProductDto);
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return _mapper.Map<ProductDto>(product);
        }

        public async Task<ProductDto> UpdateProductAsync(int id, UpdateProductDto updateProductDto)
        {
            var existingProduct = await _context.Products.FindAsync(id);
            if (existingProduct == null)
            {
                return null;
            }

            _mapper.Map(updateProductDto, existingProduct); // Mapiranje na postojeći entitet
            await _context.SaveChangesAsync();
            return _mapper.Map<ProductDto>(existingProduct);
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return false;
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ProductExistsAsync(int id)
        {
            return await _context.Products.AnyAsync(e => e.Id == id);
        }

        // Metoda za smanjenje/povećanje stanja proizvoda
        public async Task<bool> UpdateProductStockAsync(int productId, int quantityChange)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null)
            {
                return false; // Proizvod ne postoji
            }

            // Provera da li ima dovoljno na stanju ako se smanjuje
            if (quantityChange < 0 && product.KolicinaNaStanju < Math.Abs(quantityChange))
            {
                return false; // Nema dovoljno na stanju
            }

            product.KolicinaNaStanju += quantityChange;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}