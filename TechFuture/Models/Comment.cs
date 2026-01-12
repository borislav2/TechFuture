using System.ComponentModel.DataAnnotations;

namespace TechFuture.Models
{
    public class Comment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(500)]
        public string Content { get; set; }

        public string Author { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.Now;

        // Релация към Article
        public int ArticleId { get; set; }
        public virtual Article Article { get; set; }
        public string AuthorName { get; internal set; }
    }
}