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

            if (category == null)
            {
                return NotFound();
            }

            return Ok(category);
        }

        [HttpPost]
        public async Task<ActionResult<CreateCategoryDto>> CreateCategory(Category category)
        {
            var created = await _categoryService.CreateAsync(category);

            return Ok(created);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Category?>> UpdateCategory(int id, UpdateCategoryDto category)
        {
            var update = await _categoryService.UpdateAsync(id, category);

            if (update == null)
            {
                return NotFound();
            }

            return Ok(update);

        }
    }
}
