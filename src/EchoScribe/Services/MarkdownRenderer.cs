using Ganss.Xss;
using Markdig;
using System.Text.RegularExpressions;
namespace EchoScribe.Services;

public partial class MarkdownRenderer
{
    private readonly MarkdownPipeline pipeline = new MarkdownPipelineBuilder().DisableHtml().UseAdvancedExtensions().Build();
    public string Render(string? markdown)
    {
        // Only allow safe HTML from Markdown; no raw embedded scripts or unsafe URLs.
        var sanitizer = new HtmlSanitizer();
        return sanitizer.Sanitize(Markdig.Markdown.ToHtml(markdown ?? "", pipeline));
    }
    public static string Slug(string title)
    {
        var slug = NonSlug().Replace(title.ToLowerInvariant(), "-").Trim('-');
        return string.IsNullOrEmpty(slug) ? "post" : slug[..Math.Min(140, slug.Length)];
    }
    [GeneratedRegex("[^a-z0-9]+")] private static partial Regex NonSlug();
}
