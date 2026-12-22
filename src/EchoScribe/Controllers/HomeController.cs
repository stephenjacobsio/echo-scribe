using EchoScribe.Models;
using EchoScribe.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EchoScribe.Controllers;
public class HomeController(BlogDb db, MarkdownRenderer markdown) : Controller
{
    [HttpGet("/")]
    public async Task<IActionResult> Index(string? q, string? tag)
    {
        var all = await db.Posts.AsNoTracking().Where(p => p.Published).OrderByDescending(p => p.PublishedAt).ToListAsync();
        q = (q ?? "").Trim(); tag = (tag ?? "").Trim();
        var tags = all.SelectMany(p => p.TagList).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(t => t).ToArray();
        var posts = all.Where(p => (string.IsNullOrEmpty(q) || (p.Title+" "+p.Summary+" "+p.Markdown+" "+p.Tags).Contains(q,StringComparison.OrdinalIgnoreCase)) &&
            (string.IsNullOrEmpty(tag) || p.TagList.Contains(tag,StringComparer.OrdinalIgnoreCase))).ToList();
        return View(new BlogIndex(posts,q,tag,tags));
    }
    [HttpGet("/posts/{slug}")]
    public async Task<IActionResult> Post(string slug)
    {
        var post = await db.Posts.AsNoTracking().SingleOrDefaultAsync(p => p.Slug == slug && p.Published);
        if (post is null) return NotFound();
        ViewData["ContentHtml"] = markdown.Render(post.Markdown);
        return View(post);
    }
    [Route("/error")] public IActionResult Error() => Problem("Something went wrong.");
}
