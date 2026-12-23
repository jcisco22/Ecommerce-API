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
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAllCategories()
        {
            var categories = await _categoryService.GetAllAsync();

            var dtos = categories.Select(c => new CategoryDto
            {
                CategoryId = c.CategoryId,
                Name = c.Name
            });

            if (categories == null)
            {
                return NotFound();
            }

            return Ok(dtos);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<CategoryDto>> GetById(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            var dto = new CategoryDto
            {
                CategoryId = category.CategoryId,
                Name = category.Name
            };

            return Ok(dto);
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
        public async Task<ActionResult<CategoryDto>> UpdateCategory(int id, UpdateCategoryDto dto)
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
