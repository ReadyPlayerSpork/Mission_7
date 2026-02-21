# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build & Run Commands

```bash
dotnet build              # Build the project
dotnet run                # Run the app (HTTP: localhost:5191, HTTPS: localhost:7057)
```

No test project exists in this repository.

## Architecture

ASP.NET Core MVC app (.NET 10.0) for managing Joel Hilton's movie collection. Uses Entity Framework Core with SQLite.

**Project is named `Mission_6` in the .csproj/solution files despite being in a "Mission #7" directory.**

### Key paths

- `Program.cs` — Entry point, middleware pipeline, DB seeding (seeds 3 movies if empty via `EnsureCreated()`)
- `Models/Movie.cs` — Movie entity with data annotation validation (Category, Title, Year, Director, Rating required; Edited, LentTo, Notes optional)
- `Data/MovieDbContext.cs` — EF Core DbContext configured for SQLite
- `Controllers/HomeController.cs` — Home page and About page
- `Controllers/MoviesController.cs` — Movie CRUD (Index lists all sorted by title, Add GET/POST with validation)
- `Views/` — Razor templates using `_Layout.cshtml` as shared layout

### Database

- SQLite database at `movies.sqlite` (connection string `MovieDb` in `appsettings.json`)
- No EF Core migrations — uses `Database.EnsureCreated()` at startup
- Movie model constraints: Year range 1900–2100, Rating must match `G|PG|PG-13|R`, Notes max 25 chars

### Styling

Custom cinema/theater theme using CSS variables (`--cinema-bg`, `--cinema-curtain`, `--cinema-gold`) with Google Fonts (Cinzel, Source Serif 4). Bootstrap for layout.

## Project Requirements

`instructions.txt` contains the assignment spec: shared nav, home page with photo, "Get to Know Joel" page, movie entry form with validation, and a collection view page backed by SQLite.
