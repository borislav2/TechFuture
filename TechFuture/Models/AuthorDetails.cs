using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechFuture.Models
{
    public class AuthorDetails
    {
        [Key]
        public int Id { get; set; }

        public string Biography { get; set; }

        public string Nickname { get; set; }

        // Връзката към системния потребител (IdentityUser)
        [Required]
        public string UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual IdentityUser User { get; set; }
    }
}