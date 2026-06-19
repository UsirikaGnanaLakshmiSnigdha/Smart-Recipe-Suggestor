using MySql.Data.MySqlClient;
using SmartRecipeSuggestor.Models;

namespace SmartRecipeSuggestor.Repositories
{
    public class RecipeIngredientRepository
    {
        private readonly string _connectionString;

        public RecipeIngredientRepository(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")!;
        }

        public void AddMapping(RecipeIngredient mapping)
        {
            using MySqlConnection connection =
                new MySqlConnection(_connectionString);

            string query = @"
            INSERT INTO RecipeIngredients
            (
                RecipeId,
                IngredientId
            )
            VALUES
            (
                @RecipeId,
                @IngredientId
            )";

            MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@RecipeId",
                mapping.RecipeId);

            command.Parameters.AddWithValue(
                "@IngredientId",
                mapping.IngredientId);

            connection.Open();

            command.ExecuteNonQuery();
        }
    }
}