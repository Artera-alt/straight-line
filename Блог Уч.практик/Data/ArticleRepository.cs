using System.Data.SqlClient;
using Блог_Уч.практик.Models;

namespace Блог_Уч.практик.Data
{
    public class ArticleRepository(IConfiguration config)
    {
        private readonly string _connStr = config.GetConnectionString("DefaultConnection")!;

        private async Task<(SqlConnection, SqlCommand)> CreateCmdAsync(string sql, params (string, object?)[] p)
        {
            var conn = new SqlConnection(_connStr);
            await conn.OpenAsync();
            var cmd = new SqlCommand(sql, conn);
            foreach (var (k, v) in p) cmd.Parameters.AddWithValue(k, v ?? DBNull.Value);
            return (conn, cmd);
        }

        private async Task ExecAsync(string sql, params (string, object?)[] p)
        {
            var (conn, cmd) = await CreateCmdAsync(sql, p);
            using (conn) using (cmd) await cmd.ExecuteNonQueryAsync();
        }

        private static Article Map(SqlDataReader r) => new()
        {
            Id = r.GetInt32(0),
            Title = r.GetString(1),
            Lead = r.IsDBNull(2) ? null : r.GetString(2),
            Content = r.GetString(3),
            PublishedAt = r.GetDateTime(4),
            CategoryId = r.GetInt32(5),
            Category = r.IsDBNull(6) ? null : new Categories { Name = r.GetString(6) }
        };

        public async Task<List<Article>> GetArticlesAsync(string? slug = null, string? search = null)
        {
            var sql = @"SELECT a.Id, a.Title, a.Lead, a.Content, a.PublishedAt, a.CategoryId, c.Name,
                        (SELECT COUNT(*) FROM Comments cm WHERE cm.ArticleId = a.Id)
                        FROM Articles a LEFT JOIN Categories c ON a.CategoryId = c.Id
                        WHERE (@s IS NULL OR c.Slug = @s) AND (@q IS NULL OR a.Title LIKE '%'+@q+'%' OR a.Lead LIKE '%'+@q+'%')
                        ORDER BY a.PublishedAt DESC";
            var (conn, cmd) = await CreateCmdAsync(sql, ("@s", slug), ("@q", string.IsNullOrWhiteSpace(search) ? null : search));
            using var _ = conn; using var __ = cmd; using var r = await cmd.ExecuteReaderAsync();
            var list = new List<Article>();
            while (await r.ReadAsync())
            {
                var a = Map(r);
                a.Comments = [.. Enumerable.Range(0, r.GetInt32(7)).Select(_ => new Comment())];
                list.Add(a);
            }
            return list;
        }

        public async Task<Article?> GetArticleByIdAsync(int id)
        {
            var sql = @"SELECT a.Id, a.Title, a.Lead, a.Content, a.PublishedAt, a.CategoryId, c.Name FROM Articles a LEFT JOIN Categories c ON a.CategoryId = c.Id WHERE a.Id = @id;
                        SELECT Id, AuthorName, Text, CreatedAt, ArticleId FROM Comments WHERE ArticleId = @id ORDER BY CreatedAt DESC;";
            var (conn, cmd) = await CreateCmdAsync(sql, ("@id", id));
            using var _ = conn; using var __ = cmd; using var r = await cmd.ExecuteReaderAsync();
            if (!await r.ReadAsync()) return null;
            var a = Map(r);
            if (await r.NextResultAsync())
                while (await r.ReadAsync())
                    a.Comments.Add(new() { Id = r.GetInt32(0), AuthorName = r.GetString(1), Text = r.GetString(2), CreatedAt = r.GetDateTime(3), ArticleId = r.GetInt32(4) });
            return a;
        }

        public Task AddArticleAsync(Article a) => ExecAsync("INSERT INTO Articles (Title, Lead, Content, CategoryId, PublishedAt) VALUES (@t, @l, @c, @cat, GETUTCDATE())", ("@t", a.Title), ("@l", a.Lead), ("@c", a.Content), ("@cat", a.CategoryId));
        public Task UpdateArticleAsync(Article a) => ExecAsync("UPDATE Articles SET Title=@t, Lead=@l, Content=@c, CategoryId=@cat WHERE Id=@id", ("@id", a.Id), ("@t", a.Title), ("@l", a.Lead), ("@c", a.Content), ("@cat", a.CategoryId));
        public Task DeleteArticleAsync(int id) => ExecAsync("DELETE FROM Articles WHERE Id=@id", ("@id", id));
    }
}