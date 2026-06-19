using SmartRecipeSuggestor.Models;
using SmartRecipeSuggestor.Repositories;

namespace SmartRecipeSuggestor.Services;

    public class RecipeService
    {
        private readonly RecipeRepository _recipeRepository;

        public RecipeService(RecipeRepository recipeRepository)
        {
            _recipeRepository = recipeRepository;
        }

        public List<Recipe> GetAllRecipes()
        {
            return _recipeRepository.GetAllRecipes();
        }

        public int AddRecipeAndReturnId
(
    Recipe recipe
)
        {
            return _recipeRepository
                .AddRecipeAndReturnId(recipe);
        }
        public void DeleteRecipe(int id)
        {
            _recipeRepository.DeleteRecipe(id);
        }

        public List<Recipe> SearchRecipes(string ingredients)
        {
            return _recipeRepository
                .SearchRecipes(ingredients);
        }

        public Recipe GetRecipeById(int id)
        {
            return _recipeRepository
                .GetRecipeById(id);
        }
    }
