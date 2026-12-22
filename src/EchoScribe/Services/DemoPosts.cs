using EchoScribe.Models;
namespace EchoScribe.Services;
public static class DemoPosts
{
    public static Post[] Create() => [
        new() { Title="The quiet art of building small things", Slug="the-quiet-art-of-building-small-things", Summary="A demo essay about choosing simplicity, making progress and finding the joy in finishing.", Tags="Design, Engineering", Published=true, PublishedAt=DateTime.UtcNow.AddDays(-2), Markdown="# Start with the smallest useful thing\n\nA small project that works is worth more than a grand architecture that never ships.\n\n## Keep the feedback loop short\n\n- Pick one useful feature.\n- Build it and test it.\n- Share the result.\n\n> Good software makes the complicated feel simple.\n\nThis is a demonstration post, not a personal article." },
        new() { Title="Notes on learning in public", Slug="notes-on-learning-in-public", Summary="An example of a simple, readable post in EchoScribe.", Tags="Writing, Learning", Published=true, PublishedAt=DateTime.UtcNow.AddDays(-4), Markdown="Writing helps clarify what we understand. Document small discoveries, including mistakes.\n\n## Make it concrete\n\nUse examples, not jargon. Share what changed and why.\n\n```csharp\nConsole.WriteLine(\"Hello, EchoScribe!\");\n```\n\nThis is a demonstration post." },
        new() { Title="The next chapter", Slug="the-next-chapter", Summary="A sample draft visible only in the studio.", Tags="Writing", Markdown="This private draft is ready to edit." }
    ];
}
