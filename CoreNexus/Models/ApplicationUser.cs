using Microsoft.AspNetCore.Identity;

namespace CoreNexus.Models
{
    public class ApplicationUser : IdentityUser
    {
        public bool IsBlocked { get; set; }

        public virtual ICollection<Friendship> SentRequests { get; set; } = new List<Friendship>();
        public virtual ICollection<Friendship> ReceivedRequests { get; set; } = new List<Friendship>();
    }
}