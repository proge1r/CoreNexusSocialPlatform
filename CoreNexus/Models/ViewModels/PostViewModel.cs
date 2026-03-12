using CoreNexus.Models;
using System.ComponentModel.DataAnnotations;

namespace CoreNexus.Models.ViewModels
{
    public class PostViewModel
    {
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public PostVisibility Visibility { get; set; }
    }
}