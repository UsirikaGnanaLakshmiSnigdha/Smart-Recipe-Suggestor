using MySql.Data.MySqlClient;
using SmartRecipeSuggestor.Models;

namespace SmartRecipeSuggestor.Repositories
{
    public class IngredientRepository
    {
        private readonly string _connectionString;

        public IngredientRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public List<Ingredient> GetAllIngredients()
        {
            List<Ingredient> ingredients = new List<Ingredient>();

            using (MySqlConnection connection = new MySqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Ingredients";

                MySqlCommand command =
                    new MySqlCommand(query, connection);

                connection.Open();

                MySqlDataReader reader =
                    command.ExecuteReader();

                while (reader.Read())
                {
                    Ingredient ingredient = new Ingredient();

                    ingredient.IngredientId =
                        Convert.ToInt32(reader["IngredientId"]);

                    ingredient.IngredientName =
                        reader["IngredientName"].ToString()!;

                    ingredients.Add(ingredient);
                }
            }

            return ingredients;
        }

        public void AddIngredient(Ingredient ingredient)
        {
            using (MySqlConnection connection = new MySqlConnection(_connectionString))
            {
                string query =
                    "INSERT INTO Ingredients(IngredientName) VALUES(@IngredientName)";

                MySqlCommand command =
                    new MySqlCommand(query, connection);

                command.Parameters.AddWithValue(
                    "@IngredientName",
                    ingredient.IngredientName);

                connection.Open();

                command.ExecuteNonQuery();
            }
        }

        public void DeleteIngredient(int id)
        {
            using (MySqlConnection connection = new MySqlConnection(_connectionString))
            {
                string query =
                    "DELETE FROM Ingredients WHERE IngredientId=@IngredientId";

                MySqlCommand command =
                    new MySqlCommand(query, connection);

                command.Parameters.AddWithValue(
                    "@IngredientId",
                    id);

                connection.Open();

                command.ExecuteNonQuery();
            }
        }
    }
}