using System.ComponentModel.DataAnnotations;

namespace CoreNexus.Models
{
    public enum PostVisibility { Public, Private, ForFriends }

    public class Post
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public PostVisibility Visibility { get; set; }

        public string AuthorId { get; set; } = string.Empty;
        public virtual ApplicationUser? Author { get; set; }
    }
}