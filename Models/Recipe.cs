namespace SmartRecipeSuggestor.Models
{
    public class Recipe
    {
        public int RecipeId { get; set; }

        public string RecipeName { get; set; }="";

        public string Description { get; set; }="";

        public string Instructions { get; set; }="";

        public int CategoryId { get; set; }

        public string ImagePath { get; set; }="";
    }
}