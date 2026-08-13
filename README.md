# Smart Task Manager API

A full-featured Task Manager REST API built with **ASP.NET Core 8**, **Entity Framework Core**, and a clean
**Repository + Unit of Work** architecture.

## What changed from the original repo

The uploaded project (`smart-task-manager-Api/task-manager`) was an early ASP.NET Core skeleton with a few issues
that would prevent it from compiling or working correctly:

- `ITaskServices` was declared as a `class` instead of an `interface`, and its methods had no bodies — the project
  wouldn't build.
- The service (`TaskService`) called `AppDbContext` directly — there was no repository layer at all.
- Most CRUD methods (`GetTaskById`, `UpdateTask`, `DeleteTask`) were commented out; only `Create` and `GetAll`
  existed, and the controller only exposed `Create`.
- No DTO validation, no error handling, no filtering/sorting/pagination.

This project rebuilds it from the ground up with a proper layered architecture and complete functionality.

## Architecture

```
Controllers        → HTTP layer (routing, status codes)
Services            → Business logic, DTO <-> Entity mapping, validation rules
Repositories        → Data access abstraction over EF Core (Repository Pattern)
UnitOfWork          → Coordinates repositories sharing one DbContext/transaction
Data (AppDbContext) → EF Core model configuration
Models              → Entities (TaskItem, Category)
Dtos                → Request/response contracts
Common              → ApiResponse envelope, PagedResult, custom exceptions
Middlewares         → Global exception handling
```

**Repository Pattern flow:** `Controller → Service → IUnitOfWork → IRepository<T> → DbContext`

- `IGenericRepository<T>` / `GenericRepository<T>` — generic CRUD shared by every entity.
- `ITaskRepository` / `TaskRepository` — adds task-specific queries (filtering, searching, sorting, pagination).
- `ICategoryRepository` / `CategoryRepository` — adds category-specific queries (name uniqueness, eager-loaded tasks).
- `IUnitOfWork` / `UnitOfWork` — exposes `Tasks` and `Categories` repositories plus a single `SaveChangesAsync()`,
  so a single controller action that touches multiple repositories still commits as one transaction.

Services never touch `DbContext` directly — only the repositories do. This makes it easy to swap the persistence
layer (e.g. to Dapper, MongoDB, or a different EF provider) without changing controllers or business logic, and
makes unit testing services trivial by mocking `IUnitOfWork`.

## Features

- Full CRUD for **Tasks** and **Categories**
- Task filtering by `status`, `priority`, `categoryId`, `overdue`, `dueBefore`/`dueAfter`
- Free-text search across title/description
- Sorting (`sortBy`: title / duedate / priority / status / createdat, `sortDirection`: asc / desc)
- Pagination (`pageNumber`, `pageSize`, capped at 100)
- Separate `PATCH /api/tasks/{id}/status` endpoint for quick status updates
- Consistent `ApiResponse<T>` envelope (`success`, `message`, `data`, `errors`) on every response
- Centralized exception handling middleware (404 / 400 / 409 / 500 all return clean JSON, no stack traces leaked)
- Enums serialized as readable strings ("Pending", "High", etc.) in JSON
- Swagger / OpenAPI docs at `/swagger`
- SQLite by default — zero external database setup required to run locally

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Running the project

```bash
cd TaskManagerApi
dotnet restore
dotnet run
```

The API starts on `http://localhost:5253` (see `Properties/launchSettings.json`) and opens Swagger UI at
`http://localhost:5253/swagger`. A `taskmanager.db` SQLite file is created automatically on first run — no
manual migration step needed.

### Switching to SQL Server / PostgreSQL

1. Update the connection string in `appsettings.json`.
2. In `Program.cs`, swap `options.UseSqlite(...)` for `options.UseSqlServer(...)` (the `Microsoft.EntityFrameworkCore.SqlServer`
   package is already referenced in the `.csproj`), or add the `Npgsql.EntityFrameworkCore.PostgreSQL` package for Postgres.
3. For production, generate real EF Core migrations instead of relying on `EnsureCreated()`:
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```
   and change `db.Database.EnsureCreated()` to `db.Database.Migrate()` in `Program.cs`.

## API Endpoints

### Tasks

| Method | Route                     | Description                              |
|--------|---------------------------|-------------------------------------------|
| GET    | `/api/tasks`               | List tasks (filter/search/sort/paginate) |
| GET    | `/api/tasks/{id}`          | Get a task by id                         |
| POST   | `/api/tasks`                | Create a task                            |
| PUT    | `/api/tasks/{id}`          | Fully update a task                      |
| PATCH  | `/api/tasks/{id}/status`   | Update only the task's status            |
| DELETE | `/api/tasks/{id}`          | Delete a task                            |

Query parameters for `GET /api/tasks`: `status`, `priority`, `categoryId`, `search`, `dueBefore`, `dueAfter`,
`overdue`, `sortBy`, `sortDirection`, `pageNumber`, `pageSize`.

### Categories

| Method | Route                  | Description        |
|--------|-------------------------|---------------------|
| GET    | `/api/categories`       | List all categories |
| GET    | `/api/categories/{id}`  | Get a category      |
| POST   | `/api/categories`       | Create a category   |
| PUT    | `/api/categories/{id}`  | Update a category   |
| DELETE | `/api/categories/{id}`  | Delete a category (blocked if tasks are attached) |

See `TaskManagerApi.http` for ready-to-run sample requests (works with the REST Client extension in VS Code or
the built-in HTTP file support in Visual Studio / Rider).

## Example: creating a task

```bash
curl -X POST http://localhost:5253/api/tasks \
  -H "Content-Type: application/json" \
  -d '{
        "title": "Finish API documentation",
        "description": "Write README and Swagger annotations",
        "priority": "High",
        "status": "Pending",
        "dueDate": "2026-08-20T00:00:00Z"
      }'
```

Response:

```json
{
  "success": true,
  "message": "Task created successfully.",
  "data": {
    "id": 1,
    "title": "Finish API documentation",
    "description": "Write README and Swagger annotations",
    "status": "Pending",
    "priority": "High",
    "dueDate": "2026-08-20T00:00:00Z",
    "isOverdue": false,
    "createdAt": "2026-08-12T10:00:00Z",
    "updatedAt": null,
    "completedAt": null,
    "categoryId": null,
    "categoryName": null
  },
  "errors": null
}
```

## Suggested next steps (not included, to keep scope focused)

- JWT authentication / user accounts + per-user task ownership
- Unit tests for services with a mocked `IUnitOfWork`
- Docker Compose setup with SQL Server/Postgres
- Rate limiting and API versioning
