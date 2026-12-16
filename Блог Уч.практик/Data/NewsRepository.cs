using System.Data.SqlClient;
using Блог_Уч.практик.Models;

namespace Блог_Уч.практик.Data
{
    public class NewsRepository
    {
        private readonly string _connectionString;

        public NewsRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<List<Article>> GetArticlesAsync(string? categorySlug = null, string? search = null)
        {
            var articles = new List<Article>();
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var sql = @"
                SELECT a.Id, a.Title, a.Lead, a.Content, a.PublishedAt, a.CategoryId, c.Name AS CategoryName,
                       (SELECT COUNT(*) FROM Comments cm WHERE cm.ArticleId = a.Id) AS CommentsCount
                FROM Articles a
                LEFT JOIN Categories c ON a.CategoryId = c.Id
                WHERE (@slug IS NULL OR c.Slug = @slug)
                  AND (@search IS NULL OR a.Title LIKE '%' + @search + '%' OR a.Lead LIKE '%' + @search + '%')
                ORDER BY a.PublishedAt DESC";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@slug", (object?)categorySlug ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@search", string.IsNullOrWhiteSpace(search) ? DBNull.Value : search);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var article = new Article
                {
                    Id = reader.GetInt32(0),
                    Title = reader.GetString(1),
                    Lead = reader.IsDBNull(2) ? null : reader.GetString(2),
                    Content = reader.GetString(3),
                    PublishedAt = reader.GetDateTime(4),
                    CategoryId = reader.GetInt32(5),
                    Category = reader.IsDBNull(6) ? null : new Categories { Name = reader.GetString(6) }
                };

                int count = reader.GetInt32(7);
                for (int i = 0; i < count; i++) article.Comments.Add(new Comment());

                articles.Add(article);
            }
            return articles;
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

        public async Task<Article?> GetArticleByIdAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var sqlArticle = @"
                SELECT a.Id, a.Title, a.Lead, a.Content, a.PublishedAt, a.CategoryId, c.Name
                FROM Articles a
                LEFT JOIN Categories c ON a.CategoryId = c.Id
                WHERE a.Id = @id";

            Article? article = null;
            using (var cmd = new SqlCommand(sqlArticle, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    article = new Article
                    {
                        Id = reader.GetInt32(0),
                        Title = reader.GetString(1),
                        Lead = reader.IsDBNull(2) ? null : reader.GetString(2),
                        Content = reader.GetString(3),
                        PublishedAt = reader.GetDateTime(4),
                        CategoryId = reader.GetInt32(5),
                        Category = reader.IsDBNull(6) ? null : new Categories { Name = reader.GetString(6) }
                    };
                }
            }

            if (article == null) return null;

            var sqlComments = "SELECT Id, AuthorName, Text, CreatedAt, ArticleId FROM Comments WHERE ArticleId = @id ORDER BY CreatedAt DESC";
            using (var cmdComm = new SqlCommand(sqlComments, conn))
            {
                cmdComm.Parameters.AddWithValue("@id", id);
                using var reader = await cmdComm.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    article.Comments.Add(new Comment
                    {
                        Id = reader.GetInt32(0),
                        AuthorName = reader.GetString(1),
                        Text = reader.GetString(2),
                        CreatedAt = reader.GetDateTime(3),
                        ArticleId = reader.GetInt32(4)
                    });
                }
            }

            return article;
        }

        public async Task AddCommentAsync(Comment comment)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var sql = "INSERT INTO Comments (AuthorName, Text, CreatedAt, ArticleId) VALUES (@AuthorName, @Text, GETUTCDATE(), @ArticleId)";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@AuthorName", comment.AuthorName);
            cmd.Parameters.AddWithValue("@Text", comment.Text);
            cmd.Parameters.AddWithValue("@ArticleId", comment.ArticleId);

            await cmd.ExecuteNonQueryAsync();
        }

        public async Task AddArticleAsync(Article article)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var sql = "INSERT INTO Articles (Title, Lead, Content, CategoryId, PublishedAt) VALUES (@Title, @Lead, @Content, @CategoryId, GETUTCDATE())";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Title", article.Title);
            cmd.Parameters.AddWithValue("@Lead", (object?)article.Lead ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Content", article.Content);
            cmd.Parameters.AddWithValue("@CategoryId", article.CategoryId);

            await cmd.ExecuteNonQueryAsync();
        }

        public async Task UpdateArticleAsync(Article article)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var sql = "UPDATE Articles SET Title = @Title, Lead = @Lead, Content = @Content, CategoryId = @CategoryId WHERE Id = @Id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", article.Id);
            cmd.Parameters.AddWithValue("@Title", article.Title);
            cmd.Parameters.AddWithValue("@Lead", (object?)article.Lead ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Content", article.Content);
            cmd.Parameters.AddWithValue("@CategoryId", article.CategoryId);

            await cmd.ExecuteNonQueryAsync();
        }

        public async Task DeleteArticleAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            using var cmd = new SqlCommand("DELETE FROM Articles WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);

            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<Customer?> ValidateUserAsync(string login, string password)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var sql = "SELECT Id, Login, Password, Role FROM Customers WHERE Login = @login AND Password = @password";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@login", login);
            cmd.Parameters.AddWithValue("@password", password);

            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new Customer
                {
                    Id = reader.GetInt32(0),
                    Login = reader.GetString(1),
                    Password = reader.GetString(2),
                    Role = reader.GetString(3)
                };
            }
            return null;
        }
    }
}
