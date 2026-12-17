using System.Data.SqlClient;
using Блог_Уч.практик.Models;

namespace Блог_Уч.практик.Data
{
    public class CommentRepository
    {
        private readonly string _connectionString;

        public CommentRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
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
    }
}