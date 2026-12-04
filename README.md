# Library Management System

A full-stack library management project with an Angular frontend and an ASP.NET Core Web API. The application interface is in Turkish.

## Features

- User registration and login with ASP.NET Core Identity and JWT
- Book listing, search, stock tracking, adding and deleting books
- Borrowing, returning and viewing borrowed books
- REST API with repository and service layers, EF Core migrations and Swagger
- Backend endpoints for user administration and role assignment; the admin frontend is not implemented yet.

## Tech stack

Angular 21, TypeScript, PrimeNG, C#, ASP.NET Core 8, Entity Framework Core, SQL Server LocalDB, Swagger.

## Local setup

Requirements: .NET 8 SDK, SQL Server LocalDB (Windows) or a configured SQL Server instance, Node.js compatible with Angular 21 (e.g. Node 22.12+ in the 22.x line), npm, and EF Core 8 CLI.

### Backend

From the repository root:

```powershell
cd backend/KutuphaneAPI
dotnet restore
dotnet user-secrets init
# Generate a fresh random secret locally (at least 32 bytes).
# Replace the placeholder; never commit the actual value.
dotnet user-secrets set "Jwt:Key" "<YOUR_RANDOM_SECRET>"
dotnet dev-certs https --trust
dotnet ef database update
dotnet run --launch-profile https
```

If EF tooling is not installed, install a compatible 8.x version of `dotnet-ef`. The original project references EF Core Tools 10.0.8 alongside EF Core 8 packages; if restore or tooling fails, align the Tools package with the runtime EF Core 8 version. The default connection uses Windows LocalDB; override `ConnectionStrings:DefaultConnection` via user secrets if needed. The API uses `https://localhost:7044` and Swagger in development.

### Frontend

In a separate terminal from the repository root:

```bash
cd frontend
npm ci
npm start
```

Open http://localhost:4200. The frontend API URLs use the HTTPS launch profile port 7044.

## Project status

Academic/personal development project, not production-ready. The admin UI is a placeholder; authorization rules for book modifications need review. The original application has not been build-tested after packaging. The embedded JWT key was removed; configure a new key locally. Do not reuse the old key.
