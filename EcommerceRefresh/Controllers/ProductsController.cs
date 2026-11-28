using EcommerceRefresh.DTO_s;
using EcommerceRefresh.Models;
using EcommerceRefresh.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceRefresh.Controllers
{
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
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAllAsync(int page, int pageSize,int pageNumber)
        {
            pageNumber = Math.Max(pageNumber, 1);
            pageSize = Math.Clamp(pageSize, 1, 50);

            var products = await _productService.GetAllAsync(page, pageSize);

            if (products == null)
            {
                return NotFound();
            }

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

            var createdProduct = new ProductDto
            {
                ProductId = created.ProductId,
                ProductName = created.ProductName,
                Price = created.Price,
                CategoryName = created.Category?.Name
            };


            return Ok(createdProduct);
        }

        [HttpDelete("{id}")]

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
