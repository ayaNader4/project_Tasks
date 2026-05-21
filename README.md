# Project Management API

A clean, simple backend API built with **ASP.NET Core 9**, **Clean Architecture**, **Entity Framework Core**, and **JWT Authentication**.

---

## Architecture Overview

```
ProjectManagement/
├── src/
│   ├── ProjectManagement.Domain/          # Entities, Enums, Repository Interfaces
│   ├── ProjectManagement.Application/     # DTOs, Service Interfaces, Service Implementations
│   ├── ProjectManagement.Infrastructure/  # EF Core DbContext, Repository Implementations, Migrations
│   └── ProjectManagement.API/            # Controllers, Middleware, Program.cs
├── docs/
│   └── ProjectManagement.postman_collection.json
├── Dockerfile
├── docker-compose.yml
└── README.md
```

### Layers
- **Domain** — Pure C# entities and interfaces, no external dependencies.
- **Application** — Business logic, service interfaces, DTOs. Depends only on Domain.
- **Infrastructure** — EF Core, SQL Server, concrete repository implementations.
- **API** — ASP.NET Core controllers, middleware, DI wiring.

---

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9)
- SQL Server (local or Docker)

---

## Setup — Option A: Local

### 1. Clone the repository

```bash
git clone <your-repo-url>
cd ProjectManagement
```

### 2. Update the connection string

Edit `src/ProjectManagement.API/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=ProjectManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### 3. Run the API

```bash
cd src/ProjectManagement.API
dotnet run
```

Migrations are applied automatically on startup.

### 4. Open Swagger

Navigate to: `http://localhost:5000/swagger`

---

## Setup — Option B: Docker

```bash
docker-compose up --build
```

API available at: `http://localhost:8080/swagger`

---

## API Endpoints

### Authentication
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/auth/register` | Register new user |
| POST | `/api/auth/login` | Login and get JWT token |

### Projects (requires Bearer token)
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/projects` | Get all projects |
| GET | `/api/projects/{id}` | Get project by ID |
| POST | `/api/projects` | Create project |
| PUT | `/api/projects/{id}` | Update project |
| DELETE | `/api/projects/{id}` | Delete project |

### Tasks (requires Bearer token)
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/projects/{projectId}/tasks` | Get tasks by project |
| POST | `/api/projects/{projectId}/tasks` | Create task |
| PATCH | `/api/projects/{projectId}/tasks/{taskId}/status` | Update task status |
| DELETE | `/api/projects/{projectId}/tasks/{taskId}` | Delete task |

---

## Enums

### TaskStatus
| Value | Name |
|-------|------|
| 0 | Todo |
| 1 | InProgress |
| 2 | Done |

### TaskPriority
| Value | Name |
|-------|------|
| 0 | Low |
| 1 | Medium |
| 2 | High |

---

## Response Format

All responses follow a consistent wrapper:

```json
{
  "success": true,
  "message": "Success",
  "data": { ... }
}
```

---

## Running Migrations Manually

```bash
cd src/ProjectManagement.API
dotnet ef migrations add <MigrationName> --project ../ProjectManagement.Infrastructure
dotnet ef database update
```

---

## Design Decisions

- **Clean Architecture** with strict layer separation and dependency inversion.
- **Generic ApiResponse wrapper** for consistent API responses.
- **Global Exception Middleware** to handle all unhandled exceptions gracefully.
- **Cascade delete** — deleting a project removes all its tasks; deleting a user removes all their projects.
- Users can only access their own projects and tasks (ownership enforced at the service layer).
