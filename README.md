# EchoScribe

EchoScribe is a lightweight Markdown blogging platform built with ASP.NET Core MVC, C#, Entity Framework Core and SQLite. It replaces the original microservices proposal with one small, maintainable application. Readers browse published writing; the author signs in to create, preview, edit, publish and unpublish articles.

## Features

- Responsive public journal, individual article pages, search and tags.
- Username/password-protected single-author studio with a draft/published workflow.
- Split-pane Markdown editor and live, sanitized preview.
- Persistent SQLite database; published posts keep stable slugs when edited.
- Cookie authentication, antiforgery validation and login rate limiting.
- Optional demonstration posts and an automated HTTP smoke test.

## Run locally

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). No Docker, Node.js, PostgreSQL or cloud account is required.

```sh
git clone https://github.com/stephenjacobsio/echo-scribe.git
cd echo-scribe
export ASPNETCORE_ENVIRONMENT=Development
export ECHOSCRIBE_ADMIN_USERNAME='author'
export ECHOSCRIBE_ADMIN_PASSWORD='replace-with-a-strong-unique-password'
export ECHOSCRIBE_SEED_DEMO=true  # optional sample content
dotnet run --project src/EchoScribe --urls http://localhost:5080
```

Visit **http://localhost:5080** to read the journal or **http://localhost:5080/studio** to sign in using the username and password you supplied above (the default username is `author`). On Windows PowerShell, use `$env:ECHOSCRIBE_ADMIN_PASSWORD = 'your-password'` and equivalent environment assignments.

The database is created under `src/EchoScribe/App_Data/echo.db` unless `ECHOSCRIBE_DB` specifies another file. Back up that file to preserve your content. Never commit the database or admin password. Set `ECHOSCRIBE_SEED_DEMO` only to create example content in a new empty database.

## Project layout

- `src/EchoScribe/Controllers` – public journal and authenticated author routes
- `src/EchoScribe/Models` – post entity, input validation and EF Core context
- `src/EchoScribe/Services` – Markdown rendering and sample posts
- `src/EchoScribe/Views` – Razor views
- `src/EchoScribe/wwwroot` – CSS and editor JavaScript
- `tests/smoke.py` – HTTP smoke test against an isolated SQLite database

## Build and test

```sh
dotnet build src/EchoScribe
python3 tests/smoke.py
```

The smoke test exercises studio access, antiforgery checks, drafts, safe Markdown previews, publication, search, tags, and deletion against a temporary database.

## Deployment notes

Use a .NET-capable host with HTTPS, a persistent writable volume for SQLite and a strong secret stored in the host's environment. The built-in username/password login is intended for a single-author MVP; multi-user accounts, publishing approval and comments are future extensions. Application storage and the authentication keys must be persisted across restarts for reliable hosting. No infrastructure is provisioned by this repository.

MIT license. See [LICENSE](LICENSE).
