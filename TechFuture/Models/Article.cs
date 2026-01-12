using System.ComponentModel.DataAnnotations;

namespace TechFuture.Models
{
    public class Article
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 5)]
        public required string Title { get; set; }

        public required string Content { get; set; }


        public DateTime CreatedOn { get; set; } = DateTime.Now;

        public int CategoryId { get; set; }
        public required Category Category { get; set; }

        public int AuthorId { get; set; }
        public required AuthorDetails Author { get; set; }

        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<ArticleTag> ArticleTags { get; set; } = new List<ArticleTag>();
    }
}
