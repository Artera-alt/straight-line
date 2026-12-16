namespace Блог_Уч.практик.Models
{
    public class Categories
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public int SortOrder { get; set; }
        public List<Article> Articles { get; set; } = new();
    }
}
