# NotesApi

A simple Notes API built with **C# .NET 7**, **Entity Framework Core**, and **SQLite**.

## Features

- Full CRUD for notes (`Title` and `Content`)
- SQLite database (`notes.db`) with EF Core
- Minimal API structure
- Ready for extension with Swagger / OpenAPI (optional)

## Requirements

- .NET 7 SDK
- Visual Studio 2022 / VS Code
- Optional: Postman or curl for testing API endpoints

## Getting Started

1. **Clone the repository**

```bash
git clone <your-repo-url>
cd NotesApi
```

2. **Restore packages**

```bash
dotnet restore
```

3. Apply migrations (creates notes.db)

```bash
dotnet ef database update
```

4. Run the API

```bash
dotnet run
```

- The API will run at: http://localhost:5173 (HTTP)

- Default endpoints:
  - GET /api/notes/{id}
  - POST /api/notes

Test API using Postman, curl, or any HTTP client.

## Notes

Properties in Note class are required (Title and Content)

HTTPS redirection may show a warning in development; you can safely use HTTP.

---
