# Portfolio – Full-Stack (Visual Studio 2026 · .NET 11 · React + Bootstrap 5.3.9)

Solution layout:

    PortfolioFullStack.sln
    ├── Portfolio.API/          ASP.NET Core Web API, net11.0 (port 5080)
    │   ├── Controllers/        /api/profile, /api/projects, /api/blog, /api/services,
    │   │                       /api/resume, /api/testimonials, /api/contact
    │   ├── Models/             DTOs / records with data-annotation validation
    │   └── Services/           IPortfolioDataService + seeded PortfolioDataService
    └── Portfolio.Client/       React + Vite client (port 5173), Visual Studio .esproj

## Run in Visual Studio 2026

1. Install the ".NET 11 SDK" (or the matching .NET version) and the "JavaScript and TypeScript" workload.
2. Open `PortfolioFullStack.sln`.
3. Right-click the solution → **Set Startup Projects** → **Multiple startup projects**, set both
   `Portfolio.API` and `Portfolio.Client` to **Start**. Press F5.
4. API: http://localhost:5080 · OpenAPI document: http://localhost:5080/openapi/v1.json
5. Client: http://localhost:5173 (requests to `/api` are proxied to the API by Vite).

## Run from a terminal

    cd Portfolio.API
    dotnet run

    cd ../Portfolio.Client
    npm install
    npm run dev

## Endpoints

| Method | Route                  | Notes                                              |
|--------|------------------------|----------------------------------------------------|
| GET    | /api/profile           | Name, bio, socials, skill groups                   |
| GET    | /api/projects          | Optional `?category=webapp|mobileapp|frontend|backend` |
| GET    | /api/projects/{slug}   | Project + full case study (404 if unknown)         |
| GET    | /api/blog              | Post listing (no bodies)                           |
| GET    | /api/blog/{slug}       | Full post with body and optional code sample       |
| GET    | /api/services          | Packages and feature matrix                        |
| GET    | /api/resume            | Experience, projects, skills, education, awards    |
| GET    | /api/testimonials      | Carousel testimonials                              |
| POST   | /api/contact           | 202 Accepted on success; 400 ProblemDetails on invalid input |

## Notes

- Content is seeded in `PortfolioDataService.cs`. Replace it with a database-backed implementation of
  `IPortfolioDataService` without changing controllers.
- Contact messages are logged, not stored or emailed.
- CORS allows `http://localhost:5173` (configured in `appsettings.json` under `Cors:AllowedOrigins`).
