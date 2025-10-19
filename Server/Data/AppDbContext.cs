using Microsoft.EntityFrameworkCore;
using Shared.Models;

namespace Server.Data;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<ThreadPost> ThreadPosts { get; set; }
    public DbSet<Message> Messages { get; set; }
}