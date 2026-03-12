namespace CoreNexus.Models
{
    public class Friendship
    {
        public int Id { get; set; }

        public string RequesterId { get; set; } = string.Empty;
        public ApplicationUser? Requester { get; set; }

        public string ReceiverId { get; set; } = string.Empty;
        public ApplicationUser? Receiver { get; set; }

        public bool IsAccepted { get; set; }
    }
}