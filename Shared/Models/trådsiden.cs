namespace Shared.Models
{
    public class ThreadPost
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;

        // Enten tekstindhold eller et link
        public string? TextContent { get; set; }
        public string? Url { get; set; }

        // Simpelt brugernavn (ingen login)
        public string UserName { get; set; } = string.Empty;

        // Dato + stemmer
        public DateTime Created { get; set; } = DateTime.UtcNow;
        public int Votes { get; set; } = 0;

        // Relation til kommentarer
        public List<Message> Messages { get; set; } = new();
    }
}
