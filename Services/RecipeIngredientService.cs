using SmartRecipeSuggestor.Models;
using SmartRecipeSuggestor.Repositories;

namespace SmartRecipeSuggestor.Services;
    public class RecipeIngredientService
    {
        private readonly RecipeIngredientRepository _repository;

        public RecipeIngredientService
        (
            RecipeIngredientRepository repository
        )
        {
            _repository = repository;
        }

        public void AddMapping
        (
            RecipeIngredient mapping
        )
        {
            _repository.AddMapping(mapping);
        }
    }
