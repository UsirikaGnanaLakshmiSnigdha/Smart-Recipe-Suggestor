using MySql.Data.MySqlClient;
using SmartRecipeSuggestor.Models;

namespace SmartRecipeSuggestor.Repositories
{
    public class CategoryRepository
    {
        private readonly string _connectionString;

        public CategoryRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public List<Category> GetAllCategories()
        {
            List<Category> categories = new List<Category>();

            using (MySqlConnection connection = new MySqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Categories";

                MySqlCommand command = new MySqlCommand(query, connection);

                connection.Open();

                MySqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Category category = new Category();

                    category.CategoryId =
                        Convert.ToInt32(reader["CategoryId"]);

                    category.CategoryName =
                        reader["CategoryName"].ToString()!;

                    categories.Add(category);
                }
            }

            return categories;
        }

        public void AddCategory(Category category)
        {
            using (MySqlConnection connection = new MySqlConnection(_connectionString))
            {
                string query =
                    "INSERT INTO Categories(CategoryName) VALUES(@CategoryName)";

                MySqlCommand command =
                    new MySqlCommand(query, connection);

                command.Parameters.AddWithValue(
                    "@CategoryName",
                    category.CategoryName);

                connection.Open();

                command.ExecuteNonQuery();
            }
        }

        public void DeleteCategory(int id)
        {
            using (MySqlConnection connection = new MySqlConnection(_connectionString))
            {
                string query =
                    "DELETE FROM Categories WHERE CategoryId=@CategoryId";

                MySqlCommand command =
                    new MySqlCommand(query, connection);

                command.Parameters.AddWithValue(
                    "@CategoryId",
                    id);

                connection.Open();

                command.ExecuteNonQuery();
            }
        }
    }
}