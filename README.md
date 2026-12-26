# A2B Fitness

A2B Fitness is an ASP.NET Core MVC web application for tracking fitness profiles and daily nutrition. Users can create an account, manage profile details, maintain food items and recipes, and record meals and daily nutrition totals.

## Technology

- ASP.NET Core MVC on .NET 8
- Entity Framework Core 8
- PostgreSQL with the Npgsql EF Core provider
- Razor views, Bootstrap, and jQuery

## Prerequisites

- Windows, macOS, or Linux
- The .NET 8 SDK
- PostgreSQL
- A PostgreSQL database with the schema expected by `ApplicationDbContext`

There are currently no EF Core migrations or SQL schema scripts in this repository. Creating an empty database is not enough to run database-backed features: the required tables, columns, keys, and sequences must also be provisioned. The schema must match the mappings in `A2B/Data/ApplicationDbContext.cs` and the model classes in `A2B/Models/`.

## Configure the database

The Development environment reads the `DefaultConnection` connection string from `A2B/appsettings.Development.json`. Configure it for your PostgreSQL server, database, username, and password. Do not commit real credentials to source control.

Alternatively, set the connection string in PowerShell for the current terminal session before running the app:

```powershell
$env:ConnectionStrings__DefaultConnection = "Host=localhost;Port=5432;Database=A2B;Username=postgres;Password=your-password"
```

Use the port on which your PostgreSQL server is listening. The repository's local Development configuration uses port `5433` by default.

## Run locally

Open a terminal in the repository root (the directory containing `A2B.sln`) and run:

```powershell
dotnet restore .\A2B.sln
dotnet build .\A2B.sln
dotnet run --project .\A2B\A2B.csproj --launch-profile http
```

When startup succeeds, open [http://localhost:5215](http://localhost:5215). To use the HTTPS profile instead:

```powershell
dotnet run --project .\A2B\A2B.csproj --launch-profile https
```

The HTTPS profile listens at [https://localhost:7102](https://localhost:7102) and also exposes HTTP at `http://localhost:5215`. If the browser does not trust the local development certificate, run `dotnet dev-certs https --trust` and accept the operating-system prompt.

Press `Ctrl+C` in the terminal to stop the application.

## Test

Run the solution's .NET test command from the repository root:

```powershell
dotnet test .\A2B.sln
```

This repository does not currently contain a test project, so there are no automated application tests to execute yet. The build command above verifies that the solution compiles. Database-backed manual checks require the PostgreSQL schema to be set up first.

## Project layout

- `A2B/Controllers/` - MVC controllers for home, diet, and profile workflows
- `A2B/Views/` - Razor pages
- `A2B/Models/` - Entity Framework model classes
- `A2B/Data/ApplicationDbContext.cs` - PostgreSQL entity and table mappings
- `A2B/wwwroot/` - Static CSS, JavaScript, and frontend libraries