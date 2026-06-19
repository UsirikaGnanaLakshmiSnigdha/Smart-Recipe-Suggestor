using MySql.Data.MySqlClient;
using SmartRecipeSuggestor.Models;



namespace SmartRecipeSuggestor.Repositories;
    public class RecipeRepository
    {
        private readonly string _connectionString;

        public RecipeRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public List<Recipe> GetAllRecipes()
        {
            List<Recipe> recipes = new List<Recipe>();

            using (MySqlConnection connection = new MySqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Recipes";

                MySqlCommand command =
                    new MySqlCommand(query, connection);

                connection.Open();

                MySqlDataReader reader =
                    command.ExecuteReader();

                while (reader.Read())
                {
                    Recipe recipe = new Recipe();

                    recipe.RecipeId =
                        Convert.ToInt32(reader["RecipeId"]);

                    recipe.RecipeName =
                        reader["RecipeName"].ToString()!;

                    recipe.Description =
                        reader["Description"].ToString()!;

                    recipe.Instructions =
                        reader["Instructions"].ToString()!;

                    recipe.CategoryId =
                        Convert.ToInt32(reader["CategoryId"]);

                    recipe.ImagePath =
                        reader["ImagePath"].ToString()!;

                    recipes.Add(recipe);
                }
            }

            return recipes;
        }

        public int AddRecipeAndReturnId(Recipe recipe)
        {
            int recipeId = 0;

            using (MySqlConnection connection =
                new MySqlConnection(_connectionString))
            {
                string query = @"
        INSERT INTO Recipes
        (
            RecipeName,
            Description,
            Instructions,
            CategoryId,
            ImagePath
        )
        VALUES
        (
            @RecipeName,
            @Description,
            @Instructions,
            @CategoryId,
            @ImagePath
        );

        SELECT LAST_INSERT_ID();
        ";

                MySqlCommand command =
                    new MySqlCommand(query, connection);

                command.Parameters.AddWithValue(
                    "@RecipeName",
                    recipe.RecipeName);

                command.Parameters.AddWithValue(
                    "@Description",
                    recipe.Description);

                command.Parameters.AddWithValue(
                    "@Instructions",
                    recipe.Instructions);

                command.Parameters.AddWithValue(
                    "@CategoryId",
                    recipe.CategoryId);

                command.Parameters.AddWithValue(
                    "@ImagePath",
                    recipe.ImagePath);

                connection.Open();

                recipeId =
                    Convert.ToInt32(
                        command.ExecuteScalar());
            }

            return recipeId;
        }
        public void DeleteRecipe(int id)
        {
            using (MySqlConnection connection = new MySqlConnection(_connectionString))
            {
                string query =
                    "DELETE FROM Recipes WHERE RecipeId=@RecipeId";

                MySqlCommand command =
                    new MySqlCommand(query, connection);

                command.Parameters.AddWithValue(
                    "@RecipeId",
                    id);

                connection.Open();

                command.ExecuteNonQuery();
            }
        }

        public List<Recipe> SearchRecipes
(
    string ingredients
)
        {
            List<Recipe> recipes =
                new List<Recipe>();

            using MySqlConnection connection =
                new MySqlConnection(_connectionString);

            string query = @"
    SELECT DISTINCT r.*
    FROM Recipes r
    INNER JOIN RecipeIngredients ri
        ON r.RecipeId = ri.RecipeId
    INNER JOIN Ingredients i
        ON ri.IngredientId = i.IngredientId
    WHERE FIND_IN_SET
    (
        i.IngredientName,
        @Ingredients
    ) > 0";

            MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@Ingredients",
                ingredients);

            connection.Open();

            MySqlDataReader reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                recipes.Add(new Recipe
                {
                    RecipeId =
                        Convert.ToInt32(
                            reader["RecipeId"])!,

                    RecipeName =
                        reader["RecipeName"].ToString()!,

                    Description =
                        reader["Description"].ToString()!,

                    Instructions =
                        reader["Instructions"].ToString()!,

                    CategoryId =
                        Convert.ToInt32(
                            reader["CategoryId"]),

                    ImagePath =
                        reader["ImagePath"].ToString()!
                });
            }

            return recipes;
        }
 

    public Recipe GetRecipeById(int id)
    {
        {
            Recipe recipe = null;

            using (MySqlConnection connection =
                new MySqlConnection(_connectionString))
            {
                string query =
                    "SELECT * FROM Recipes WHERE RecipeId = @RecipeId";

                MySqlCommand command =
                    new MySqlCommand(query, connection);

                command.Parameters.AddWithValue(
                    "@RecipeId",
                    id);

                connection.Open();

                MySqlDataReader reader =
                    command.ExecuteReader();

                if (reader.Read())
                {
                    recipe = new Recipe
                    {
                        RecipeId =
                            Convert.ToInt32(
                                reader["RecipeId"]),

                        RecipeName =
                            reader["RecipeName"].ToString()!,

                        Description =
                            reader["Description"].ToString()!,

                        Instructions =
                            reader["Instructions"].ToString()!,

                        CategoryId =
                            Convert.ToInt32(
                                reader["CategoryId"]),

                        ImagePath =
                            reader["ImagePath"].ToString()!
                    };
                }
            }

            return recipe;
        }
    }
    }