using Microsoft.AspNetCore.Mvc;
using SmartRecipeSuggestor.Models;
using SmartRecipeSuggestor.Services;

namespace SmartRecipeSuggestor.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IngredientController : ControllerBase
    {
        private readonly IngredientService _ingredientService;

        public IngredientController
        (
            IngredientService ingredientService
        )
        {
            _ingredientService = ingredientService;
        }

        [HttpGet]
        public IActionResult GetAllIngredients()
        {
            var ingredients =
                _ingredientService.GetAllIngredients();

            return Ok(ingredients);
        }

        [HttpPost]
        public IActionResult AddIngredient
        (
            [FromBody] Ingredient ingredient
        )
        {
            _ingredientService.AddIngredient(ingredient);

            return Ok(new
            {
                message = "Ingredient added successfully"
            });
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteIngredient(int id)
        {
            _ingredientService.DeleteIngredient(id);

            return Ok(new
            {
                message = "Ingredient deleted successfully"
            });
        }
    }
}