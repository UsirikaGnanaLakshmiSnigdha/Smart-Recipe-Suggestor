namespace SmartRecipeSuggestor.Models
{
    public class RecipeRequest
    {
        public string RecipeName { get; set; }="";

        public string Description { get; set; }="";
        public string Instructions { get; set; }="";

        public int CategoryId { get; set; }

        public string ImagePath { get; set; }="";

        public List<int> IngredientIds { get; set;}
    }
}