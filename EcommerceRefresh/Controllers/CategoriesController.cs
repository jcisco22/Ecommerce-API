using EcommerceRefresh.DTO_s;
using EcommerceRefresh.Models;
using EcommerceRefresh.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceRefresh.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAllCategories()
        {
            var category = await _categoryService.GetAllAsync();

            var dto = category.Select(c => new CategoryDto
            {
                CategoryId = c.CategoryId,
                Name = c.Name
            });

            if (category == null)
            {
                return NotFound();
            }

            return Ok(category);
        }

        [HttpGet("{id}")]

        public async Task<ActionResult<CategoryDto>> GetById(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);

            var dto = new CategoryDto
            {
                CategoryId = category.CategoryId,
                Name = category.Name
            };

            if (category == null)
            {
                return NotFound();
            }

            return Ok(category);
        }

        [HttpPost]
        public async Task<ActionResult<CategoryDto>> CreateCategory(CreateCategoryDto dtocategory)
        {
            var category = new Category
            {
                Name = dtocategory.Name
            };

            var created = await _categoryService.CreateAsync(category);

            var createdDto = new CategoryDto
            {
                CategoryId = created.CategoryId,
                Name = created.Name
            };

            return Ok(createdDto);
        }


        [HttpPut("{id}")]
        public async Task<ActionResult<CategoryDto?>> UpdateCategory(int id, UpdateCategoryDto dto)
        {
            var updated = await _categoryService.UpdateAsync(id, dto);

            if (updated == null)
            {
                return NotFound();
            }

            var display = new CategoryDto 
            {
                CategoryId = updated.CategoryId,
                Name = updated.Name,
            };

            return Ok(display);

        }
    }
}
