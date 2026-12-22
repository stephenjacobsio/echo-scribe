using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EchoScribe.Models;

public class Post
{
    public int Id { get; set; }
    [MaxLength(140)] public string Title { get; set; } = "";
    [MaxLength(180)] public string Slug { get; set; } = "";
    [MaxLength(260)] public string Summary { get; set; } = "";
    public string Markdown { get; set; } = "";
    [MaxLength(240)] public string Tags { get; set; } = "";
    public bool Published { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PublishedAt { get; set; }
    public string[] TagList => Tags.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
}

public class BlogDb(DbContextOptions<BlogDb> options) : DbContext(options)
{
    public DbSet<Post> Posts => Set<Post>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Post>().HasIndex(post => post.Slug).IsUnique();
    }
}

public class PostInput
{
    public int Id { get; set; }
    [Required, StringLength(140)] public string Title { get; set; } = "";
    [StringLength(260)] public string? Summary { get; set; }
    [Required, StringLength(100000)] public string Markdown { get; set; } = "";
    [StringLength(240)] public string? Tags { get; set; }
}

public record BlogIndex(IReadOnlyList<Post> Posts, string Query, string Tag, IReadOnlyList<string> Tags);
