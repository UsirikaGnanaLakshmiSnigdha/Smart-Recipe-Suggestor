using Microsoft.AspNetCore.Mvc;
using SmartRecipeSuggestor.Models;
using SmartRecipeSuggestor.Services;
using MySql.Data.MySqlClient;

namespace SmartRecipeSuggestor.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecipeController : ControllerBase
{
    private readonly RecipeService _recipeService;
    private readonly RecipeIngredientService _recipeIngredientService;

    public RecipeController
    (
        RecipeService recipeService
    )
    {
        _recipeService = recipeService;
    }

    [HttpGet]
    public IActionResult GetAllRecipes()
    {
        var recipes =
            _recipeService.GetAllRecipes();

        return Ok(recipes);
    }

    [HttpPost("CreateRecipe")]
    public IActionResult CreateRecipe
(
[FromBody] RecipeRequest request
)
    {
        Recipe recipe = new Recipe
        {
            RecipeName = request.RecipeName,
            Description = request.Description,
            Instructions = request.Instructions,
            CategoryId = request.CategoryId,
            ImagePath = request.ImagePath
        };

        int recipeId =
            _recipeService
            .AddRecipeAndReturnId(recipe);

        foreach (var ingredientId
                in request.IngredientIds)
        {
            RecipeIngredient mapping =
                new RecipeIngredient
                {
                    RecipeId = recipeId,
                    IngredientId = ingredientId
                };

            _recipeIngredientService.AddMapping(mapping);

            //_repository.AddMapping(mapping);
        }

        return Ok();
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteRecipe(int id)
    {
        _recipeService.DeleteRecipe(id);

        return Ok(new
        {
            message = "Recipe deleted successfully"
        });
    }

    [HttpGet("Search")]
    public IActionResult Search(string ingredients)
    {
        var recipes =
            _recipeService.SearchRecipes(ingredients);

        return Ok(recipes);
    }

    [HttpPost("UploadImage")]
    public async Task<IActionResult> UploadImage
(
IFormFile file
)
    {
        if (file == null)
        {
            return BadRequest();
        }

        string fileName =
            Guid.NewGuid() +
            Path.GetExtension(file.FileName);

        string folder =
            Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "images",
                "recipes"
            );

        if (!Directory.Exists(folder))
        {
            Directory.CreateDirectory(folder);
        }

        string filePath =
            Path.Combine(folder, fileName);

        using (var stream =
            new FileStream(
                filePath,
                FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return Ok(fileName);
    }
    

    [HttpGet("{id}")]
    public IActionResult GetRecipeById(int id)
    {
        var recipe =
            _recipeService.GetRecipeById(id);

        if (recipe == null)
        {
            return NotFound();
        }

        return Ok(recipe);
    }

}