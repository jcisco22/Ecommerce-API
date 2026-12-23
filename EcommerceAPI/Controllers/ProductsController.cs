using EcommerceAPI.DTO_s;
using EcommerceAPI.Models;
using EcommerceAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAllAsync(int pageNumber = 1, int pageSize = 10)
        {
            pageNumber = Math.Max(pageNumber, 1);
            pageSize = Math.Clamp(pageSize, 1, 50);

            var products = await _productService.GetAllAsync(pageNumber, pageSize);

            var dtos = products.Select(p => new ProductDto
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                Price = p.Price,
                CategoryName = p.Category?.Name

            }).ToList();

            return Ok(dtos);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<ProductDto>> GetByIdAsync(int id)
        {
            var product = await _productService.GetByIdAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            var dto = new ProductDto
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Price = product.Price,
                CategoryName = product.Category?.Name
            };
            return Ok(dto);
        }

        [HttpPost]
        public async Task<ActionResult<ProductDto>> Create(CreateProductDto dtoProduct)
        {
            var product = new Product
            {
                ProductName = dtoProduct.ProductName,
                Price = dtoProduct.Price,
                CategoryId = dtoProduct.CategoryId

            };

            var created = await _productService.CreateAsync(product);

            if (created == null)
            {
                return BadRequest("Category does not exist.");
            }

            var createdProduct = new ProductDto
            {
                ProductId = created.ProductId,
                ProductName = created.ProductName,
                Price = created.Price,
                CategoryName = created.Category?.Name
            };


            return Ok(createdProduct);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProductDto>> UpdateProduct(int id, UpdateProductDto dto)
        {
            var updated = await _productService.UpdateAsync(id, dto);

            if (updated == null)
            {
                return NotFound("Product or category not found.");
            }

            var productDto = new ProductDto
            {
                ProductId = updated.ProductId,
                ProductName = updated.ProductName,
                Price = updated.Price,
                CategoryName = updated.Category?.Name
            };

            return Ok(productDto);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult>Delete(int id)
        {
            var success = await _productService.DeleteAsync(id);

            if (!success)
            {
                return NotFound();
            }

            return NoContent();

        }
    }
}
