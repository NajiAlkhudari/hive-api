# hive-api — ASP.NET Core 8 API

## Role
Main backend API for the Hive platform. Serves all apps: dashboard, booking, mobile, super.

## Current State
Copied from the original `Book` project. It is a working single-tenant booking API.
The goal is to transform it into a multi-tenant SaaS API.

## Architecture — Clean Architecture (6 layers)
```
Book.API/          Controllers, Middleware, Program.cs
Book.Common/       DTOs, Exceptions, Mapping (AutoMapper)
Book.DB/           DbContext, Models, Migrations, Enums
Book.Repository/   Repository interfaces + implementations
Book.Service/      Business logic services
Book.Utils/        Helpers and utilities
```

## What to KEEP from the original
- All existing folder structure and patterns
- Existing controllers logic (will be extended, not replaced)
- Repository pattern
- Existing DTOs and mappings
- Existing migrations (will add new ones on top)

## What to BUILD (SaaS transformation)
1. Add `tenants` table and `TenantResolver` middleware
2. Add `tenant_id` column to all tenant-scoped tables
3. Add `subscriptions` and `plans` tables
4. Add new roles: tenant_admin, tenant_staff, provider
5. Add `providers` table (doctors/specialists)
6. Add `platform_clients` table (cross-tenant client accounts)
7. Add SignalR hub for real-time notifications
8. Add `device_tokens` table for push notifications

## Key Conventions
- Namespace root: `Hive.API`, `Hive.DB`, etc. (rename from Book.* when touching a file)
- New migrations: always named `Add{Feature}_{TableName}`
- Every new DB model must have: `Id`, `TenantId`, `CreatedAt`, `UpdatedAt`
- Every controller action must validate TenantId from HttpContext.Items["TenantId"]
- Use `ICurrentTenantService` to get TenantId — never read it manually

## Database
- Engine: PostgreSQL
- ORM: Entity Framework Core 8
- Connection string key: `HiveConnection`
- Migration command: `dotnet ef migrations add MigrationName --project Book.DB --startup-project Book.API`

## API Route Structure
```
/api/public/*      No auth — public booking pages
/api/auth/*        Login, refresh token
/api/tenant/*      Requires tenant context + JWT
/api/super/*       Requires super_admin JWT
```

## Do NOT
- Do not remove existing working endpoints
- Do not change the repository pattern
- Do not add business logic inside controllers
