# DevCardResumeWithReact

A full-stack developer portfolio, resume, and blog application built with **ASP.NET Core Web API (.NET 11)** and **React 19 + Vite 8**. The solution combines a responsive DevCard-inspired interface with a dedicated API for profile, projects, services, resume content, testimonials, and contact submissions.

## Project Preview

![DevCardResumeWithReact](images/IMG_2680.jpeg)

## Overview

DevCardResumeWithReact is designed as a personal portfolio website for software developers. Visitors can explore professional information, browse project case studies, read blog posts, review services, and send a contact message.

The repository contains a Visual Studio solution with an ASP.NET Core backend and a React frontend.

## Features

- **Home pages** – primary and alternate home layouts with profile information, skills, testimonials, and featured projects.
- **Portfolio** – project gallery with Web App, Mobile App, Frontend, and Backend category filters.
- **Project details** – individual case studies with requirements, approach, results, and testimonials.
- **Services** – service descriptions and package/pricing comparison.
- **Resume** – experience, projects, skills, education, awards, languages, and interests.
- **Blog** – card and list layouts, individual post pages, and code highlighting.
- **Contact form** – client-side form experience backed by server-side validation and field-level error responses.
- **Appearance controls** – dark mode and ten selectable colour themes, persisted in browser storage.
- **Responsive interface** – layout adapts to desktop, tablet, and mobile screens.
- **API integration** – frontend data is loaded through a shared API client and React hook.

## Technology Stack

| Layer | Technologies |
|---|---|
| Backend | ASP.NET Core Web API, .NET 11, C#, OpenAPI |
| Frontend | React 19, Vite 8, React Router 7 |
| UI | Bootstrap 5.3.9, Swiper, Font Awesome 6 |
| Content utilities | highlight.js |
| Development | Visual Studio 2026, .NET SDK, Node.js 20.19+ |
| Code quality | ESLint 10 |

## Solution Structure

```text
DevCardResumeWithReact/
├── DevCardResumeWithReact.slnx
├── DevCardResumeWithReact.Server/
│   ├── Controllers/
│   ├── Models/
│   ├── Services/
│   ├── Properties/
│   ├── Program.cs
│   └── appsettings.json
├── devcardresumewithreact.client/
│   ├── public/
│   │   └── assets/
│   ├── src/
│   │   ├── components/
│   │   ├── config/
│   │   ├── context/
│   │   ├── hooks/
│   │   ├── pages/
│   │   └── services/
│   ├── package.json
│   └── vite.config.js
├── images/
│   └── Theme.JPG
└── README.md
```

## Prerequisites

Install the following tools before running the application:

- **Visual Studio 2026** with the ASP.NET and web development and JavaScript/TypeScript workloads.
- **.NET 11 SDK**.
- **Node.js 20.19 or later** (required by Vite 8).
- npm (included with Node.js).

## Getting Started

### Run with Visual Studio

1. Clone or download this repository.
2. Open `DevCardResumeWithReact.slnx` in Visual Studio 2026.
3. Set `DevCardResumeWithReact.Server` as the startup project.
4. Press **F5** to start the backend and the React development server through the SPA proxy.
5. Open the application at:

   `https://localhost:60415`

If the development HTTPS certificate is not trusted, run:

```bash
dotnet dev-certs https --trust
```

### Run from the command line

Start the API:

```bash
cd DevCardResumeWithReact.Server
dotnet run
```

In a second terminal, install and start the React client:

```bash
cd devcardresumewithreact.client
npm install
npm run dev
```

Use the client URL shown by Vite. The configured Visual Studio SPA proxy URL is `https://localhost:60415`.

## Local URLs and Ports

| Service | URL | Configuration |
|---|---|---|
| API (HTTP) | `http://localhost:5107` | `Properties/launchSettings.json` |
| API (HTTPS) | `https://localhost:7262` | `Properties/launchSettings.json` |
| React client / SPA proxy | `https://localhost:60415` | Server project configuration |

During development, the client sends `/api` requests through the Vite proxy. The proxy target is read from `ASPNETCORE_URLS`, which Visual Studio configures through the launch profile.

## API Endpoints

All API endpoints return JSON using camelCase property names.

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/profile` | Profile details, photos, contact information, social links, and skills |
| GET | `/api/projects` | Project collection; supports an optional category filter |
| GET | `/api/projects/{slug}` | Project details and case study |
| GET | `/api/blog` | Blog post list |
| GET | `/api/blog/{slug}` | Individual blog post and optional code sample |
| GET | `/api/services` | Service packages and comparison data |
| GET | `/api/resume` | Resume sections and professional history |
| GET | `/api/testimonials` | Testimonials for the carousel |
| POST | `/api/contact` | Validates a contact message |
| GET | `/openapi/v1.json` | OpenAPI document (Development environment only) |

Supported project category values are `webapp`, `mobileapp`, `frontend`, and `backend`.

### Test the API

Open `DevCardResumeWithReact.Server.http` in Visual Studio and use **Send Request** to test the sample API calls.

Example contact request:

```json
{
  "name": "Jane Doe",
  "email": "jane@example.com",
  "service": "Standard",
  "message": "Hi, I would like to discuss a project."
}
```

A valid contact request returns `202 Accepted`. Invalid input returns `400 Bad Request` with field-level validation errors.

## Configuration

### CORS

Allowed client origins are configured in:

`DevCardResumeWithReact.Server/appsettings.json`

Add the deployed frontend origin to `Cors:AllowedOrigins` when hosting the client separately.

### Client API URL

In development, the frontend uses the `/api` path and the Vite proxy forwards requests to the API.

To configure a direct API URL, create a `.env` file in `devcardresumewithreact.client`:

```env
VITE_API_BASE_URL=http://localhost:5107/api
```

## Customising the Content

The sample portfolio content is currently seeded in:

`DevCardResumeWithReact.Server/Services/PortfolioDataService.cs`

Update this service to customise:

- Profile and contact information
- Projects and case studies
- Blog posts
- Services and pricing
- Resume sections
- Testimonials

Other customisation points:

- **Navigation and portfolio labels:** `devcardresumewithreact.client/src/config/ui.js`
- **Theme stylesheets:** `devcardresumewithreact.client/public/assets/css/`
- **Theme switcher options:** `devcardresumewithreact.client/src/components/ThemeSwitcher.jsx`

To connect a database, implement `IPortfolioDataService` using the preferred data store and register that implementation in `Program.cs`. The existing controllers can continue using the service abstraction.

## Current Limitations

- Contact submissions are validated and logged, but are not currently persisted or emailed. Configure a mail or storage provider in `ContactController.cs` to receive messages.
- Portfolio content is sample data and should be replaced with the owner's real information.
- The current data service is in-memory; runtime changes are not retained after the server restarts.
- Unknown `/api/...` routes may fall through to the React application. Add an API-specific fallback if strict API 404 responses are required.

## Troubleshooting

| Issue | Suggested fix |
|---|---|
| HTTPS certificate warning | Run `dotnet dev-certs https --trust` and restart the browser |
| Client reports that content could not load | Confirm the API is running and the Vite proxy target matches its URL |
| CORS error | Add the frontend origin to `Cors:AllowedOrigins` |
| Port already in use | Change the port in `launchSettings.json` and keep the SPA proxy URL in sync |
| Vite reports an unsupported Node version | Install Node.js 20.19 or later |

## Credits

The interface is based on the DevCard visual design concept. This repository adapts that presentation into a full-stack application using an ASP.NET Core Web API and a React frontend.

## License

Check the repository for licensing information before redistributing or reusing the project.
