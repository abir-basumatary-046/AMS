# Asset Management System (AMS)

This repository contains a three-part Asset Management System (AMS) prototype with:

- **Backend**: .NET 10 Web API (clean architecture: Endpoints → UseCases → DataAccess)
- **Database**: EF Core 8 with SQL Server LocalDB (entities, fluent API, migrations, constraints)
- **Frontend**: React + TypeScript + Vite, Bulma CSS

What has been implemented

- EF Core entities and Fluent API: unique constraints (EmployeeCode/Email/AssetTag), purchase cost check, filtered unique index for active assignments
- Backend: Repositories, Services, Controllers, DTOs, Exception middleware, Swagger / OpenAPI enabled, CORS configured
- Frontend: Vite + React + TypeScript app, axios API client, custom hooks (`useEmployees`, `useAssets`, `useAssignments`), pages for Dashboard/Employees/Assets
- UI features: Right-side drawer for creating employees/assets and assigning assets, Bulma styling with a retro color theme, client-side pagination for lists

Tech stack

- Backend: .NET 10, Entity Framework Core 8
- Database: SQL Server LocalDB (via EF Core migrations)
- Frontend: React 18, TypeScript, Vite, Bulma, axios
- Tooling: npm, dotnet CLI, Swagger (Swashbuckle)

Run locally

1. Backend (API)
   - Ensure .NET SDK 8/10 is installed.
   - Open a terminal in the `Backend` project folder and run migrations (if needed):

```bash
cd D:\AMS\Backend
dotnet build
dotnet ef database update
dotnet run --project Backend.csproj --urls http://localhost:5000
```

    - Swagger UI will be available at `http://localhost:5000/swagger` when running.

2. Frontend (UI)
   - Node.js (>=16) and npm installed.
   - From the `Frontend` folder:

```bash
cd D:\AMS\Frontend
npm install
npm run dev
```

    - Open the app at `http://localhost:5173` (Vite default).

Environment / API base URL

- The frontend reads `VITE_API_URL` from `.env` (default `http://localhost:5000/api`). To override, create a `.env` in `Frontend` with `VITE_API_URL=http://localhost:5000/api`.

Files of interest

- Backend: `Backend/Program.cs`, `Backend/DataAccess/ApplicationDbContext.cs`, `Backend/Endpoints/*` (controllers)
- Frontend: `Frontend/src/services/api.ts`, `Frontend/src/hooks/`, `Frontend/src/pages/EmployeesPage.tsx`, `Frontend/src/pages/AssetsPage.tsx`, `Frontend/src/components/RightDrawer.tsx`

Git / Push checklist

1. Add a `.gitignore` (this repo now contains one at repository root).
2. Initialize a git repository (if you haven't):

```bash
cd D:\AMS
git init
git add .
git commit -m "Initial AMS project import"
```

3. Create a GitHub repository (via web UI or `gh` CLI). Then add the remote and push:

```bash
git remote add origin https://github.com/<your-username>/<your-repo>.git
git branch -M main
git push -u origin main
```

Notes & next steps

- The app uses client-side pagination; for large datasets consider implementing server-side pagination in the backend (endpoints accepting `page` and `pageSize`).
- Add more validation and tests as needed. Consider seeding more realistic data for demoing.
- Avoid committing secrets — add them to `.env` and ensure `.gitignore` excludes them.

If you want, I can:

- Create the git repo for you (requires GitHub access/token), or
- Run through the git commands and help resolve push errors if you paste them here.
