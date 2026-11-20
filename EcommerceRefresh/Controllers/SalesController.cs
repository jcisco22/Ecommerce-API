using EcommerceRefresh.DTO_s;
using EcommerceRefresh.Models;
using EcommerceRefresh.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceRefresh.Controllers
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
        public async Task<ActionResult<IEnumerable<Sale>>> GetAllAsync()
        {
            var sale = await _service.GetAllAsync();

            var saleDtos = sale.Select(s => new SaleDto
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

            if (sale == null)
            {
                return NotFound();
            }

            return Ok(sale);

        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Sale>> GetByIdAsync(int id)
        {
            var sale = await _service.GetByIdAsync(id);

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

            if (sale == null)
            {
                return NotFound();
            }
            return Ok(sale);
        }


        [HttpPost]

        public async Task<ActionResult<SaleDto>> CreateSale(CreateSaleDto dto)
        {
            var sale = await _service.CreateAsync(dto);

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
