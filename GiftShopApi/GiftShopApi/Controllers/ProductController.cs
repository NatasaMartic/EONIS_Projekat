using GiftShopApi.DTOs;
using GiftShopApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GiftShopApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        // GET: api/Products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts()
        {
            var products = await _productService.GetAllProductsAsync();
            return Ok(products);
        }

        // GET: api/Products/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProduct(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }



        // POST: api/Products
        // Zahteva autorizaciju ADMIN-a
        [HttpPost]
        // [Authorize(Roles = "Admin")] // Dodaj ovo kada implementiramo autorizaciju
        public async Task<ActionResult<ProductDto>> PostProduct(CreateProductDto createProductDto)
        {
            var productDto = await _productService.CreateProductAsync(createProductDto);
            return CreatedAtAction(nameof(GetProduct), new { id = productDto.Id }, productDto);
        }

        // PUT: api/Products/5
        // Zahteva autorizaciju ADMIN-a
        [HttpPut("{id}")]
        // [Authorize(Roles = "Admin")] // Dodaj ovo kada implementiramo autorizaciju
        public async Task<IActionResult> PutProduct(int id, UpdateProductDto updateProductDto)
        {
            if (!await _productService.ProductExistsAsync(id))
            {
                return NotFound();
            }

            var updatedProduct = await _productService.UpdateProductAsync(id, updateProductDto);

            if (updatedProduct == null)
            {
                // Ovo bi se desilo samo ako proizvod ne postoji, što smo već proverili,
                // ali ostavljamo za generičku grešku
                return BadRequest();
            }

            return NoContent();
        }

        // DELETE: api/Products/5
        // Zahteva autorizaciju ADMIN-a
        [HttpDelete("{id}")]
        // [Authorize(Roles = "Admin")] // Dodaj ovo kada implementiramo autorizaciju
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var deleted = await _productService.DeleteProductAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}