namespace Блог_Уч.практик.Models
{
    public class Article
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Lead { get; set; }
        public string Content { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public DateTime PublishedAt { get; set; } = DateTime.UtcNow;
        public bool IsMainNews { get; set; }
        public bool IsImportant { get; set; }

        public int CategoryId { get; set; }
        public Categories? Category { get; set; }

        public List<Comment> Comments { get; set; } = new();
    }
}
