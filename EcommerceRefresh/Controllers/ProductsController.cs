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
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAllAsync()
        {
            var products = await _productService.GetAllAsync();
            
            if (products == null)
            {
                return NotFound();
            }

            return Ok(products);
        }

        [HttpGet("{id}")]

        public async Task<ActionResult<ProductDto>> GetByIdAsync(int id)
        {
            var products = await _productService.GetByIdAsync(id);

            if (products == null)
            {
                return NotFound();
            }

            return Ok(products);
        }

        [HttpPost]

        public async Task<ActionResult<Product>> CreateAsync(Product product)
        {
            var created = await _productService.CreateAsync(product);

            return Ok(created);
        }
    }
}
