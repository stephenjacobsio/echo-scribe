using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using EchoScribe.Models;
using EchoScribe.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace EchoScribe.Controllers;
[Authorize]
[Route("studio")]
public class StudioController(BlogDb db, IConfiguration config, MarkdownRenderer markdown) : Controller
{
    [AllowAnonymous, HttpGet("login")] public IActionResult Login() => User.Identity?.IsAuthenticated == true ? RedirectToAction(nameof(Index)) : View();
    [AllowAnonymous, HttpPost("login"), EnableRateLimiting("login")]
    public async Task<IActionResult> Login(string username, string password)
    {
        var expected = config["ECHOSCRIBE_ADMIN_PASSWORD"];
        var expectedUsername = config["ECHOSCRIBE_ADMIN_USERNAME"] ?? "author";
        if (string.IsNullOrWhiteSpace(expected) || expected.Length < 12)
        {
            ModelState.AddModelError("", "Set ECHOSCRIBE_ADMIN_PASSWORD (at least 12 characters) to enable the studio.");
            return View();
        }
        var incomingHash = SHA256.HashData(Encoding.UTF8.GetBytes(password ?? ""));
        var expectedHash = SHA256.HashData(Encoding.UTF8.GetBytes(expected));
        var incomingUserHash = SHA256.HashData(Encoding.UTF8.GetBytes(username ?? ""));
        var expectedUserHash = SHA256.HashData(Encoding.UTF8.GetBytes(expectedUsername));
        if (!(CryptographicOperations.FixedTimeEquals(incomingHash, expectedHash) &
              CryptographicOperations.FixedTimeEquals(incomingUserHash, expectedUserHash)))
        { ModelState.AddModelError("", "Incorrect username or password."); return View(); }
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Name, expectedUsername)],CookieAuthenticationDefaults.AuthenticationScheme)));
        return RedirectToAction(nameof(Index));
    }
    [HttpPost("logout")] public async Task<IActionResult> Logout() { await HttpContext.SignOutAsync(); return Redirect("/"); }
    [HttpGet("")] public async Task<IActionResult> Index() => View(await db.Posts.AsNoTracking().OrderByDescending(p=>p.UpdatedAt).ToListAsync());
    [HttpGet("edit/{id:int?}")] public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return View(new PostInput());
        var post=await db.Posts.FindAsync(id); if(post is null) return NotFound();
        ViewData["Published"]=post.Published;
        return View(new PostInput { Id=post.Id, Title=post.Title, Summary=post.Summary, Markdown=post.Markdown, Tags=post.Tags });
    }
    [HttpPost("save")] public async Task<IActionResult> Save(PostInput input, string intent)
    {
        var post=input.Id == 0 ? new Post() : await db.Posts.FindAsync(input.Id);
        if(post is null) return NotFound();
        if(!ModelState.IsValid) { ViewData["Published"]=post.Published; return View("Edit",input); }
        if(input.Id == 0)
        {
            var root=MarkdownRenderer.Slug(input.Title); var slug=root; var i=2;
            while(await db.Posts.AnyAsync(p=>p.Slug==slug)) slug=$"{root}-{i++}";
            post.Slug=slug; db.Posts.Add(post);
        }
        post.Title=input.Title.Trim(); post.Summary=input.Summary?.Trim() ?? ""; post.Markdown=input.Markdown;
        post.Tags=string.Join(", ",(input.Tags??"").Split(',',StringSplitOptions.TrimEntries|StringSplitOptions.RemoveEmptyEntries).Distinct(StringComparer.OrdinalIgnoreCase));
        post.UpdatedAt=DateTime.UtcNow;
        switch(intent)
        {
            case "publish": post.Published=true; post.PublishedAt ??= DateTime.UtcNow; break;
            case "unpublish": post.Published=false; post.PublishedAt=null; break;
        }
        await db.SaveChangesAsync(); TempData["Notice"]=post.Published?"Published changes saved.":"Draft saved.";
        return RedirectToAction(nameof(Index));
    }
    [HttpPost("preview")] public IActionResult Preview(string markdownText) =>
        Content(markdown.Render((markdownText??"")[..Math.Min((markdownText??"").Length,100000)]),"text/html");
    [HttpPost("delete/{id:int}")] public async Task<IActionResult> Delete(int id)
    { var p=await db.Posts.FindAsync(id); if(p is null)return NotFound(); db.Posts.Remove(p); await db.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
}
