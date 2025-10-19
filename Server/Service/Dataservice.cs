using Microsoft.EntityFrameworkCore;
using Shared.Models;
using Server.Data;

namespace Server.Service;

public class DataService
{
    private readonly AppDbContext _db;

    public DataService(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Seeder noget nyt data i databasen hvis det er nødvendigt.
    /// </summary>
    public void SeedData()
    {
        if (!_db.ThreadPosts.Any())
        {
            var post1 = new ThreadPost
            {
                Title = "Velkommen til MiniReddit!",
                TextContent = "Hej alle sammen – dette er en testtråd.",
                UserName = "Admin",
                Votes = 3
            };

            var post2 = new ThreadPost
            {
                Title = "Se mit link",
                Url = "https://dotnet.microsoft.com",
                UserName = "Mads",
                Votes = 5
            };

            _db.ThreadPosts.AddRange(post1, post2);
            _db.SaveChanges();

            _db.Messages.Add(new Message { Author = "Frede", Text = "Fedt projekt!", ThreadPostId = post1.Id, Votes = 2 });
            _db.Messages.Add(new Message { Author = "Lone", Text = "Ser spændende ud!", ThreadPostId = post2.Id });
            _db.SaveChanges();
        }
    }

    public string AddThread(string title, string? url, string? text, string author)
    {
        if (string.IsNullOrWhiteSpace(title))
            return "Title is required.";
        if (string.IsNullOrWhiteSpace(author))
            return "Author is required.";
        if (!string.IsNullOrWhiteSpace(url) && !string.IsNullOrWhiteSpace(text))
            return "Provide either text OR URL, not both.";

        var thread = new ThreadPost
        {
            Title = title.Trim(),
            Url = string.IsNullOrWhiteSpace(url) ? null : url.Trim(),
            TextContent = string.IsNullOrWhiteSpace(text) ? null : text.Trim(),
            UserName = author.Trim(),
            Created = DateTime.UtcNow,
            Votes = 0
        };

        _db.ThreadPosts.Add(thread);
        _db.SaveChanges();
        return $"Thread '{title}' created successfully.";
    }


    public List<ThreadPost> GetAllThreads()
    {
        return _db.ThreadPosts
            .Include(t => t.Messages)
            .ToList();
    }

    public ThreadPost? GetThreadById(int id)
    {
        return _db.ThreadPosts
            .Include(t => t.Messages)
            .FirstOrDefault(t => t.Id == id);
    }

    public string AddMessage(int threadId, string author, string text)
    {
        var thread = _db.ThreadPosts.FirstOrDefault(t => t.Id == threadId);
        if (thread == null)
            return "Thread not found";

        var message = new Message
        {
            Author = author.Trim(),
            Text = text.Trim(),
            ThreadPostId = threadId,
            Created = DateTime.UtcNow,   
            Votes = 0
        };

        _db.Messages.Add(message);
        _db.SaveChanges();

        return "Message added";
    }

    public string VoteThread(int id, bool upvote)
    {
        var thread = _db.ThreadPosts.Find(id);
        if (thread == null) return "Thread not found";

        thread.Votes += upvote ? 1 : -1;
        _db.SaveChanges();
        return "Vote registered";
    }

    public string VoteMessage(int id, bool upvote)
    {
        var msg = _db.Messages.Find(id);
        if (msg == null) return "Message not found";

        msg.Votes += upvote ? 1 : -1;
        _db.SaveChanges();
        return "Vote registered";
    }




}