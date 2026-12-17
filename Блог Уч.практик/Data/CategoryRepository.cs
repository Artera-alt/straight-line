using System.Data.SqlClient;
using Блог_Уч.практик.Models;

namespace Блог_Уч.практик.Data
{
    public class CategoryRepository
    {
        private readonly string _connectionString;

        public CategoryRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<string?> GetCategoryNameBySlugAsync(string slug)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            using var cmd = new SqlCommand("SELECT Name FROM Categories WHERE Slug = @slug", conn);
            cmd.Parameters.AddWithValue("@slug", slug);

            var result = await cmd.ExecuteScalarAsync();
            return result?.ToString();
        }

        public async Task<List<Categories>> GetAllCategoriesAsync()
        {
            var list = new List<Categories>();
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            using var cmd = new SqlCommand("SELECT Id, Name, Slug, SortOrder FROM Categories ORDER BY SortOrder", conn);
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new Categories
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Slug = reader.GetString(2),
                    SortOrder = reader.GetInt32(3)
                });
            }
            return list;
        }
    }
}