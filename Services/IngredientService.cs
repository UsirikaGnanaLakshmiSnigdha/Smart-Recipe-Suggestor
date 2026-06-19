using SmartRecipeSuggestor.Models;
using SmartRecipeSuggestor.Repositories;

namespace SmartRecipeSuggestor.Services;
    public class IngredientService
    {
        private readonly IngredientRepository _ingredientRepository;

        public IngredientService(IngredientRepository ingredientRepository)
        {
            _ingredientRepository = ingredientRepository;
        }

        public List<Ingredient> GetAllIngredients()
        {
            return _ingredientRepository.GetAllIngredients();
        }

        public void AddIngredient(Ingredient ingredient)
        {
            _ingredientRepository.AddIngredient(ingredient);
        }

        public void DeleteIngredient(int id)
        {
            _ingredientRepository.DeleteIngredient(id);
        }
    }
