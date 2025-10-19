namespace Shared.Models
{
    public class Message
    {
        public int Id { get; set; }
        public string Author { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;

        public DateTime Created { get; set; } = DateTime.UtcNow;
        public int Votes { get; set; } = 0;
        public int ThreadPostId { get; set; }
        public ThreadPost? ThreadPost { get; set; }
    }
}
