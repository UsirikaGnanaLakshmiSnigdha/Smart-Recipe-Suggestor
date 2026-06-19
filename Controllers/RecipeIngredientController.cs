using Microsoft.AspNetCore.Mvc;
using SmartRecipeSuggestor.Models;
using SmartRecipeSuggestor.Services;

namespace SmartRecipeSuggestor.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecipeIngredientController : ControllerBase
    {
        private readonly RecipeIngredientService _service;

        public RecipeIngredientController
        (
            RecipeIngredientService service
        )
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult AddMapping
        (
            [FromBody] RecipeIngredient mapping
        )
        {
            _service.AddMapping(mapping);

            return Ok(new
            {
                message =
                "Ingredient linked successfully"
            });
        }
    }
}