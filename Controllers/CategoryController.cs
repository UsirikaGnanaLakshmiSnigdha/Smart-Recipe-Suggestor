using Microsoft.AspNetCore.Mvc;
using SmartRecipeSuggestor.Models;
using SmartRecipeSuggestor.Services;

namespace SmartRecipeSuggestor.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly CategoryService _categoryService;

        public CategoryController(CategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public IActionResult GetAllCategories()
        {
            var categories = _categoryService.GetAllCategories();

            return Ok(categories);
        }

        [HttpPost]
        public IActionResult AddCategory([FromBody] Category category)
        {
            _categoryService.AddCategory(category);

            return Ok(new
            {
                message = "Category added successfully"
            });
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteCategory(int id)
        {
            _categoryService.DeleteCategory(id);

            return Ok(new
            {
                message = "Category deleted successfully"
            });
        }
    }
}