namespace TechFuture.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // One-to-Many релация
        public virtual ICollection<Article> Articles { get; set; } = new List<Article>();
    }
}