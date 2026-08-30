# Project Plan — Asset Management System (AMS)

This plan is divided into five parts as requested: Database, Backend, Frontend Integration, UI Dashboard, End-to-End Functionalities.

## Part 1 — Database
- Deliverables:
  - Relational schema: `Employee`, `Asset`, `AssetAssignment` tables
  - EF Core `ApplicationDbContext` and initial migration
- Tasks:
  1. Design tables with PKs, FKs, unique constraints (EmployeeCode, Email, AssetTag).
  2. Define field types, nullability, and indexes for queries (search, filters).
  3. Add seed data for quick manual testing.
  4. Create and run EF Core migration.
- Acceptance:
  - Migration applies successfully; tables created; constraints enforced.

## Part 2 — Backend
- Deliverables:
  - .NET 10 Web API with layered structure: `Endpoints`, `UseCases`, `DataAccess`.
  - REST endpoints for employees, assets, assignments, and dashboard.
  - Swagger/OpenAPI enabled for interactive API docs.
- Tasks:
  1. Implement repository interfaces and EF Core repositories.
  2. Implement use-case services with business rules (unique checks, retired asset checks, assignment rules).
  3. Implement controllers (DTOs for requests/responses) and map use-cases.
  4. Add validation, error handling (400/404/409/500), and logging.
  5. Add Swagger/OpenAPI and example responses.
- Acceptance:
  - All API endpoints respond per spec; Swagger shows endpoints and models.

## Part 3 — Frontend Integration
- Deliverables:
  - React + TypeScript client with API client services.
  - Pages for Employee and Asset management (list, add, edit, delete, search, filters).
- Tasks:
  1. Create `services/api.ts` to wrap fetch/axios calls and error handling.
  2. Implement Employee page: list, search, add/edit modal, delete confirmation.
  3. Implement Asset page: list, search, filter by type/status, add/edit, assign/return actions.
  4. Integrate with backend via Swagger endpoints (or direct URLs).
- Acceptance:
  - Frontend can perform CRUD operations and invoke assign/return endpoints.

## Part 4 — UI Dashboard
- Deliverables:
  - Dashboard page showing totals and Top-5 employees by assigned assets.
- Tasks:
  1. Backend: implement `/api/dashboard` aggregation endpoint.
  2. Frontend: create dashboard page, fetch summary and top-5, render table.
- Acceptance:
  - Dashboard shows accurate counts and top-5 table reflecting current DB.

## Part 5 — End-to-End Functionalities
- Deliverables:
  - Validations across frontend and backend.
  - End-to-end smoke tests for key flows: create employee, create asset, assign asset, return asset.
- Tasks:
  1. Create integration tests (xUnit for backend) exercising API flows.
  2. Add basic frontend Cypress / Playwright tests (optional) for UI flows.
  3. Document run steps and verification commands.
- Acceptance:
  - Tests pass locally; documentation shows how to run them.

---

## Timeline & Next Steps (first sprint)
1. Implement Database schema + initial migration
2. Implement backend core CRUD + Swagger
3. Scaffold frontend pages and API client
4. Wire assign/return flows and dashboard
5. Add basic end-to-end tests


## Notes
- Follow the rules in `.github/copilot-instructions.md` for layering and naming.
- Backend will enable Swagger for API exploration.
