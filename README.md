# Energy Consumption Tracker

Fullstack monorepo — Angular 21 frontend + .NET 10 backend (Clean Architecture + CQRS via MediatR). Shows a facilities table and a monthly production/consumption bar chart.

---

## Project structure

```
/
  backend/                  ← .NET solution (Clean Architecture)
    TEN.Api.slnx
    TEN.Domain/             ← Entities, value objects (no external deps)
    TEN.Application/        ← Use cases, CQRS queries, interfaces
    TEN.Infrastructure/     ← Implements Application interfaces (data providers)
    TEN.Api/                ← ASP.NET Core controllers, Program.cs
  frontend/                 ← Angular 21 standalone app
    src/app/
  docs/                     ← Coding standards
```

---

## How to run

### Backend
```bash
cd backend && dotnet run --project TEN.Api
```
Runs on `http://localhost:5055`.

### Frontend
```bash
cd frontend && npm install && ng serve
```
Runs on `http://localhost:4200`. Proxies `/api` calls to the backend.

---

## API endpoints

| Method | URL | Description |
|--------|-----|-------------|
| GET | `/api/energy/facilities` | Returns all 10 facilities |
| GET | `/api/energy/monthly-production` | Returns 9 months of production & consumption data |

---

## Build

```bash
# Backend
cd backend && dotnet build TEN.Api.slnx

# Frontend
cd frontend && npm run build
```
