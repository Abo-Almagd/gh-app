# Participants App

A simple **ASP.NET Core MVC** app (.NET 10) that displays a directory of participants with a
modern **Tailwind CSS** UI and role-based access control, backed by **MySQL** (EF Core / Pomelo).

This is a **learning project** — kept intentionally simple: plain HTTP, no HTTPS, no special
headers, no extra setup.

> **Running it on two machines** (app on one, database on another)?
> See **[DOCKER-DEPLOY.md](DOCKER-DEPLOY.md)** — Docker on both machines, one command each.

## Features

- **Two roles**: `Admin` (full CRUD) and `User` (read-only viewer).
- **Two seeded users** (see credentials below).
- **8 seeded participants** — Name, Salary, Age, Mobile Number, Address, Job Description.
- **Modern UI** — Tailwind CSS card grid, stat tiles, live search, gradient login,
  glassmorphism header. No Bootstrap.

## Login credentials

| Role   | Email           | Password    | Can do                     |
|--------|-----------------|-------------|----------------------------|
| Admin  | admin@app.com   | `Admin@123` | View + Add + Edit + Delete |
| Viewer | user@app.com    | `User@123`  | View only                  |

The login page has one-click buttons to auto-fill these.

## Run locally

Prerequisites: **.NET 10 SDK** and a running **MySQL 8.x** server.

1. Edit `ConnectionStrings:DefaultConnection` in [appsettings.json](appsettings.json) to point at
   your MySQL server.
2. Run:
   ```bash
   dotnet run
   ```
3. Open the URL from the console (e.g. `http://localhost:5215`).

On startup the app applies the EF Core migration (creates all tables if missing) and seeds the
roles, users, and sample participants (only if not already present).

## Run with Docker

**One machine (app + database together):**
```bash
docker compose up -d --build     # -> http://localhost:8080
```

**Two machines (app on A, database on B):** see **[DOCKER-DEPLOY.md](DOCKER-DEPLOY.md)**.

## Configuration

Set these in `appsettings.json` or as environment variables (use `__` for nesting):

| Key                                   | Default   | Purpose                              |
|---------------------------------------|-----------|--------------------------------------|
| `ConnectionStrings:DefaultConnection` | localhost | MySQL connection string              |
| `Database:ServerVersion`              | `8.0.0`   | MySQL version (so it needn't detect) |

## Project layout

```
Controllers/   AccountController, ParticipantsController (role-based CRUD), HomeController
Data/          ApplicationDbContext, DbSeeder, DesignTimeDbContextFactory
Models/        Participant, LoginViewModel
Migrations/    EF Core migrations (checked in — do not delete)
Views/         Razor views (Tailwind UI)
Dockerfile                 Multi-stage build -> runnable app image
.env.example               Copy to .env; the few values you edit for two-machine deploy
docker-compose.yml         One machine (app + MySQL together)
docker-compose.app.yml     Machine A — app only
docker-compose.db.yml      Machine B — MySQL only
DOCKER-DEPLOY.md           Two-machine deployment guide
```

## Notes

- Migrations live in [Migrations/](Migrations/) and are checked into source control. After model
  changes: `dotnet ef migrations add <Name>` (a design-time factory lets this run without a live DB).
- `.env` (real passwords) is gitignored — copy it from `.env.example`.
