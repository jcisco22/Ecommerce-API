using EcommerceAPI.DTO_s;
using EcommerceAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesController : ControllerBase
    {
        private readonly ISaleService _service;
        public SalesController(ISaleService saleService)
        {
            _service = saleService;
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<SaleDto>>> GetAllAsync(int pageNumber = 1, int pageSize = 10 )
        {
            pageNumber = Math.Max(pageNumber, 1);
            pageSize = Math.Clamp(pageSize, 1, 50);

            var sales = await _service.GetAllAsync(pageNumber, pageSize);

            var saleDtos = sales.Select(s => new SaleDto
            {
                SaleId = s.SaleId,
                Date = s.Date,
                Items = s.SaleProducts.Select(sp => new SaleProductDto
                {
                    ProductName = sp.Product.ProductName,
                    Quantity = sp.Quantity,
                    PriceAtSale = sp.PriceAtSale
                }).ToList()
            }).ToList();

            return Ok(saleDtos);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<SaleDto>> GetByIdAsync(int id)
        {
            var sale = await _service.GetByIdAsync(id);

            if (sale == null)
            {
                return NotFound();
            }

            var saleDto = new SaleDto
            {
                SaleId = sale.SaleId,
                Date = sale.Date,
                Items = sale.SaleProducts.Select(sp => new SaleProductDto
                {
                    ProductName = sp.Product.ProductName,
                    Quantity = sp.Quantity,
                    PriceAtSale = sp.PriceAtSale
                }).ToList()

            };

            return Ok(saleDto);
        }


        [HttpPost]
        [Authorize]
        public async Task<ActionResult<SaleDto>> CreateSale(CreateSaleDto dto)
        {
            var sale = await _service.CreateAsync(dto);

            if (sale == null)
                return BadRequest("Each product must exist and appear only once in a sale.");

            
            var saleDto = new SaleDto
            {
                SaleId = sale.SaleId,
                Date = sale.Date,
                Items = sale.SaleProducts.Select(sp => new SaleProductDto
                {
                    ProductName = sp.Product?.ProductName,
                    Quantity = sp.Quantity,
                    PriceAtSale = sp.PriceAtSale
                }).ToList()
            };

            return Ok(saleDto);
        }


    }
}
