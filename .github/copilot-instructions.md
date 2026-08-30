---
name: "project-architecture"
description: "Use when: creating, modifying, or reviewing backend services, frontend components, or database changes. Ensures consistent 3-layer architecture for .NET backend and React frontend structure."
applyTo: "**/*.{cs,tsx,ts,json,sql}"
---

# Project Architecture Rules

This project uses a **clean architecture** with strict separation of concerns. All agents must follow these rules.

## Backend Structure (.NET 10 Web API)

### Directory Layout

```
Backend/
├── Endpoints/              (Layer 1: API Controllers & Route Handlers)
│   ├── Controllers/
│   ├── Requests/           (DTOs for incoming requests)
│   └── Responses/          (DTOs for outgoing responses)
├── UseCases/               (Layer 2: Business Logic)
│   ├── Services/
│   ├── Interfaces/         (Service contracts)
│   └── Validators/         (Business rules validation)
├── DataAccess/             (Layer 3: Data Persistence)
│   ├── Repositories/       (Generic repository patterns)
│   ├── Entities/           (EF Core entity models)
│   ├── DbContext/          (EF Core DbContext)
│   └── Migrations/         (EF Core migrations)
├── Common/
│   ├── Exceptions/         (Custom exception types)
│   ├── Models/             (Shared domain models)
│   └── Constants/
├── Program.cs
└── appsettings.json
```

### Layer Responsibilities

| Layer          | Responsibility                                         | Rules                                       |
| -------------- | ------------------------------------------------------ | ------------------------------------------- |
| **Endpoints**  | Accept HTTP requests, validate input, return responses | ❌ NO business logic ❌ NO database access  |
| **UseCases**   | Execute business rules, orchestrate operations         | ❌ NO HTTP concerns ❌ NO direct DB queries |
| **DataAccess** | SQL queries, entity mapping, EF Core configuration     | ❌ NO business logic ❌ NO HTTP concerns    |

### Technology Stack

- **.NET 10** Web API framework
- **Entity Framework Core** (built-in ORM)
- **SQL Server LocalDB** or file-based (no external SQL required)
- **Dependency Injection**: Built-in .NET DI container (Program.cs)
- **Swagger / OpenAPI**: Enable Swagger in `Program.cs` for interactive API documentation and testing

### Naming Conventions

- Controllers: `{Feature}Controller.cs`
- Services: `I{Feature}Service.cs` (interface) + `{Feature}Service.cs` (implementation)
- Repositories: `I{Entity}Repository.cs` (interface) + `{Entity}Repository.cs` (implementation)
- Request/Response DTOs: `{Feature}Request.cs`, `{Feature}Response.cs`

---

## Frontend Structure (React + TypeScript + Tailwind CSS)

### Directory Layout

```
Frontend/
├── src/
│   ├── components/
│   │   ├── common/         (Reusable components: Button, Card, Modal, etc.)
│   │   ├── features/       (Feature-specific components)
│   │   └── layouts/        (Page layouts)
│   ├── pages/              (Page components for routing)
│   ├── hooks/              (Custom React hooks)
│   ├── services/           (API client, HTTP utilities)
│   ├── types/              (TypeScript interfaces & types)
│   ├── store/              (State management - if using Redux/Zustand)
│   ├── styles/             (Global styles, tailwind config)
│   ├── utils/              (Helper functions)
│   ├── App.tsx
│   └── main.tsx
├── tailwind.config.ts
├── tsconfig.json
├── vite.config.ts          (or Next.js config)
└── package.json
```

### Technology Stack

- **React 18+** with TypeScript
- **Tailwind CSS** for styling
- **Vite** or **Next.js** for bundling/framework
- **axios** or **fetch** for API calls (type-safe)

### Naming Conventions

- Components: PascalCase (`UserProfile.tsx`, `NavBar.tsx`)
- Hooks: camelCase with `use` prefix (`useAuth.ts`, `useFetch.ts`)
- Types/Interfaces: PascalCase with `.types.ts` suffix or in `types/` folder
- Services: camelCase (`authService.ts`, `userService.ts`)

### Styling Rules

- ✅ Use Tailwind utility classes first
- ❌ Avoid inline styles
- ❌ Minimize CSS modules (use only for complex animations)

---

## Database Structure

### Approach

- **EF Core** with **SQL Server LocalDB** (no external SQL installation needed)
- Database created via Entity Framework migrations
- Seed data via `DbContext.OnModelCreating()` or migration scripts

### File Location

```
Backend/DataAccess/
├── DbContext/
│   └── ApplicationDbContext.cs
├── Entities/
│   ├── User.cs
│   ├── Product.cs
│   └── Order.cs
└── Migrations/
    ├── 20260829_InitialCreate.cs
    └── ...
```

### Migration Workflow (for agents)

1. Modify entity models in `DataAccess/Entities/`
2. Update `ApplicationDbContext.cs` if adding new DbSet
3. Create migration: `dotnet ef migrations add {MigrationName}`
4. Apply migration: `dotnet ef database update`

---

## Communication Between Layers

### ✅ ALLOWED Patterns

**Endpoint → UseCase**

```csharp
public class UserController : ControllerBase {
    private readonly IUserService _service;

    [HttpGet("{id}")]
    public async Task<UserResponse> GetUser(int id) {
        var user = await _service.GetUserAsync(id);  // ✅ Call service
        return new UserResponse { Id = user.Id, Name = user.Name };
    }
}
```

**UseCase → DataAccess**

```csharp
public class UserService : IUserService {
    private readonly IUserRepository _repository;

    public async Task<User> GetUserAsync(int id) {
        return await _repository.GetByIdAsync(id);  // ✅ Call repository
    }
}
```

### ❌ FORBIDDEN PATTERNS

- Endpoint directly calling repository
- UseCase importing `Microsoft.AspNetCore.Mvc`
- DataAccess returning `IActionResult`
- Database logic in controllers
- HTTP-specific code outside Endpoints layer

---

## Agent Rules for Modifications

### When Creating New Features

1. **Identify the layers affected** (all 3 or just some?)
2. **Create files in correct folders** - check the directory layout
3. **Follow naming conventions** - use the patterns defined above
4. **Dependency flow**: Always: Endpoint → UseCase → DataAccess (never reverse)
5. **Validate no layer crossing** - run mental check on imports
6. **Add DTOs for Endpoint layer** - never expose entities directly
7. **Use interfaces** - all services and repositories must have interfaces in Endpoints layer

### When Modifying Existing Features

1. Check if change affects one layer or multiple
2. If DataAccess: update entity, then migrations
3. If UseCase: update service logic, then endpoint to match
4. If Endpoint: update controller only if no business rule change needed
5. Run tests to verify no layer violations

### When Reviewing Pull Requests

- Verify layer separation (use grep on imports)
- Check no business logic in controllers
- Ensure repositories have interfaces
- Validate naming conventions followed

---

## Project Initialization Checklist

- [ ] Backend: Create `.csproj` file with .NET 10 dependencies
- [ ] Backend: Set up `Program.cs` with DI container
- [ ] Backend: Create `ApplicationDbContext` with EF Core
- [ ] Backend: Enable Swagger/OpenAPI in `Program.cs`
- [ ] Frontend: Initialize React + Vite with TypeScript
- [ ] Frontend: Configure Tailwind CSS
- [ ] Database: Create initial migration for entities
- [ ] Documentation: Add README with setup instructions
- [ ] Rules: Confirm this instruction file is in `.github/`

---

## How Agents Use This

Agents will:

1. **Check this file** when making changes to any layer
2. **Validate structure** before creating new files
3. **Suggest corrections** if layer separation is violated
4. **Block forbidden patterns** (like DB access in controllers)

You can also reference this file in specific agent conversations:

> "Please review the project architecture rules in `.github/copilot-instructions.md` before proceeding."
