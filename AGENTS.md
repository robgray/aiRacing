# API Coding Standards

## Architecture
- **REPR** (Request-Endpoint-Response): Dedicated request/response per endpoint
- **CQRS** via MediatR: Commands (writes) and Queries (reads) separated
- **REST**: Standard HTTP verbs and status codes

---

## MediatR Pipeline Order

```
Request → Logging → Validation → Authorization → Handler
```

**Execution Guarantees**:
- **Handlers**: Validation passed, authorization approved, focus on business logic only
- **Validators**: Check data shape/business rules, not permissions
- **Authorizers**: User authenticated, data validated; check permissions and optionally resource existence

---

## Feature Structure

Vertical slice: `Api/Features/{FeatureName}/{Version}/`

```
Features/{Feature}/V1/
  Commands/{Operation}/
    {Operation}Command.cs      # ICommand or ICommand<TResponse>
    {Operation}Handler.cs      # ICommandHandler<TCommand>
    {Operation}Authorizer.cs   # IAuthorizationHandler<TCommand>
    {Operation}Validator.cs    # AbstractValidator<TCommand>
    {Operation}Mapper.cs       # AutoMapper Profile
  Queries/{Operation}/
    {Operation}Query.cs        # IQuery<TResponse>
    {Operation}Response.cs     # Internal response model
    {Operation}Handler.cs      # IQueryHandler<TQuery, TResponse>
    {Operation}Authorizer.cs   # IAuthorizationHandler<TQuery>
    {Operation}Validator.cs    # AbstractValidator<TQuery>
    {Operation}Mapper.cs       # AutoMapper Profile
  {Feature}Controller.cs
```

---

## Controllers

- Inherit from `MediatorController` with primary constructor syntax
- Use `[Authorize("PolicyName")]` per endpoint, not controller-level
- Call `ExecuteCommand<TCommand, TResult>()` or `ExecuteQuery<TQuery, TResponse, TDTO>()`
- Route: `/v{version}/resource-name`
- Attributes: `[ApiController]`, `[ResponseCache(CacheProfileName = "No")]`, `[Produces("application/json")]`
- All endpoints include `CancellationToken cancellationToken = default`

---

## Commands & Queries

**Commands**: `ICommand` or `ICommand<TResponse>`  
**Queries**: `IQuery<TResponse>`

---

## Handlers

**Assume validation and authorization passed.** No defensive checks needed.

```csharp
// Query Handler - Resource existence confirmed by authorizer
public class GetHandler(DataContext context, IMapper mapper) 
    : IQueryHandler<GetQuery, GetResponse>
{
    public async Task<GetResponse> Handle(GetQuery request, CancellationToken ct)
    {
        // No null check needed - authorizer confirmed existence
        var entity = await context.Entities.FindAsync([request.Id], ct);
        return mapper.Map<GetResponse>(entity);
    }
}
```

---

## Validators

Use FluentValidation. Check data shape and simple business rules only. No permission checks.

---

## Authorizers

Check permissions only. Data shape is already validated.
If the immediate resource required for permissions does not exist, a 404 should be returned through a NotFoundException thrown in the authorizer, which will be caught and handled by the global exception handler.

```csharp
// Simple permission check
public class CreateAuthorizer(IPractitionerAuthorizer auth) 
    : IAuthorizationHandler<CreateCommand>
{
    public Task<AuthorizationResult> HandleAsync(CreateCommand command, CancellationToken ct) =>
        auth.HasPermissionAsync(command.TenantId, UserAccessType.Write);
}

// With resource existence check (for queries)
public class GetAuthorizer(DataContext context, IPractitionerAuthorizer auth) 
    : IAuthorizationHandler<GetQuery>
{
    public async Task<AuthorizationResult> HandleAsync(GetQuery query, CancellationToken ct)
    {
        var resource = await context.Resources.FindAsync([query.Id], ct);
        if (resource == null) 
            return AuthorizationResult.Fail("Resource not found");
            
        return await auth.HasPermissionAsync(resource.TenantId, UserAccessType.Read);
    }
}
```

---

## Mappers

AutoMapper profiles. Map at each layer transition:
- **Commands**: `DTO → Command → Entity`
- **Queries**: `Entity → Response → DTO`

Map enums explicitly at each transition.

---

## DTOs

Located in `Core/DTO/{Feature}/V{N}/`

- Use `required` for non-nullable references
- Define operation-specific enums within DTOs
- Add XML doc comments for clarity

---

## Query Responses

Define response models **internal to query namespace** as nested classes:

```csharp
public class ListResponse
{
    public required Item[] Items { get; set; }
    public required int TotalCount { get; set; }
    
    public class Item
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
    }
}
```

---

## Naming Conventions

| Type | Pattern | Example |
|------|---------|---------|
| Controller | `{Resource}Controller` | `CustomExercisesController` |
| Command | `{Verb}{Resource}Command` | `CreateCustomExerciseCommand` |
| Query | `{Verb}{Resource}Query` | `ListCustomExercisesQuery` |
| Handler | `{Operation}Handler` | `CreateHandler` |
| Others | `{Operation}{Type}` | `CreateValidator`, `CreateMapper` |

---

## Anti-Patterns

❌ Business logic in controllers  
❌ Missing any of the 5 required files  
❌ Controller-level authorization  
❌ Direct DTO-to-Entity mapping  
❌ Returning entities from handlers  
❌ Shared response models across operations  
❌ Permission checks in validators  
❌ Validation logic in handlers

---

## Review Checklist

- [ ] Folder structure: `V{N}/{Commands|Queries}/{Operation}/`
- [ ] All 5 files present per operation
- [ ] Per-endpoint `[Authorize("Policy")]`
- [ ] Response models internal to query namespace with nested classes
- [ ] All layer transitions mapped
- [ ] Validators check data only
- [ ] Authorizers check permissions (and resource existence for queries)
- [ ] Handlers trust pipeline guarantees

---

## How to build

TL;DR — quick checklist
- Always run the repository bootstrap/build before opening a PR: on Windows run `build.cmd` (recommended).
- Run unit tests and E2E tests locally: `dotnet test Tests/Tests.csproj` and `dotnet test E2ETests/E2ETests.csproj`.
- If you need a local DB run the `Db` project: `dotnet run --project Db/Db.csproj`.
- Inspect `Api/Program.cs` and `Api/Startup/*` for DI/middleware impact when changing behavior.

Quick start (copy-paste)
- Windows (recommended, Nuke-driven):
```powershell
build.cmd
```
- PowerShell (explicit):
```powershell
powershell -ExecutionPolicy ByPass -NoProfile -File build.ps1
```
- WSL / macOS:
```bash
./build.sh
```
- Run API locally (no build):
```bash
dotnet run --project Api/Api.csproj --no-build --urls "http://localhost:5000"
```
- Run local DB helper (for integration work):
```bash
dotnet run --project Db/Db.csproj
```
- Unit tests:
```bash
dotnet test Tests/Tests.csproj
```
- E2E tests:
```bash
dotnet test E2ETests/E2ETests.csproj
```

Build & validation guidance
- Always start with `build.cmd` (Windows) or `./build.sh` (non-Windows). These scripts invoke the repository Nuke build (`Build/Build.cs`) and reproduce CI targets. Running them locally greatly reduces PR rejections.
- Fast iteration: if you've already built, use `dotnet run --no-build` for quick runs of the `Api` project.
- Run unit tests and E2E tests after changes. If tests are slow, run unit tests first, then run E2E only when necessary or in a separate job.
- If you change APIs, update corresponding tests under `Tests/` or `E2ETests/`.

Common pitfalls & troubleshooting
- SDK mismatch: `global.json` pins the .NET SDK. If builds fail with SDK version errors, use the repo scripts which will acquire the correct SDK, or install the pinned SDK locally.
- Local DB: This repo expects a local SQL Server DB named `sqldb-vald-lcl-all-api-clinicalnotes` for some workflows. Run `Db/Db.csproj` to boot local DB and load SQL assets from `Db/Sql/` when integration tests require data.
- Secrets / Auth0: Auth0 client id/secret are required for some features. See `Api/AppSettingsKeys.cs` and `Api/Infrastructure/Auth0/`. Set `Authentication__ClientId` and `Authentication__ClientSecret` as user environment variables or .NET user-secrets for the `Api` project — do not commit secrets.
- External integrations: AssemblyAI, ServiceBus, and other external clients are present. Replace or mock these for unit tests; prefer adding feature flags or test doubles rather than modifying production wiring.
- Port conflicts: check `Api/Program.cs` and `Api/Properties/launchSettings.json` for default URLs and ports before binding.

Key files and where to look
- `Api/Program.cs` — application entry; where ASP.NET builder and RunValdAppAsync are invoked.
- `Api/Startup/*` — how services, middleware, and feature toggles are wired. Read them before changing DI or middleware order.
- `Api/AppSettingsKeys.cs` — centralized configuration keys; use these to avoid hard-coded setting names.
- `Api/Features/*` — vertical-slice feature layout. New endpoints and handlers should follow this pattern: `Api/Features/{Feature}/V1/{Commands|Queries}/{Operation}/`.
- `Build/Build.cs` — Nuke build targets used by `build.*` scripts and CI.
- `Db/` — local DB runner and SQL assets used for integration tests and local development.
- `Tests/` and `E2ETests/` — unit and end-to-end tests; run these after edits.

CI, validation and release workflow
- CI mirrors the Nuke build defined in `Build/Build.cs`. To mirror CI locally, run `build.cmd` (Windows) or `./build.sh` (other platforms).
- Check for GitHub Actions under `.github/workflows/` to discover additional checks (matrix builds, linting steps). If workflow files exist, mirror those steps locally where possible.
- A safe local validation sequence for PRs:
    1. `build.cmd` (or `./build.sh`)
    2. `dotnet test Tests/Tests.csproj`
    3. `dotnet test E2ETests/E2ETests.csproj` (if applicable)

Agent (Copilot) checklist — rules to follow
1. Trust this document first. Only search the repo if the guidance here is incomplete or contradicts observed files.
2. Run `build.cmd` (Windows) or `./build.sh` before opening a PR.
3. Run unit tests and E2E tests locally when your change touches runtime behavior, API surface, or integration points.
4. Follow the vertical-slice layout when adding features. Put validators, authorizers, handlers, and mappers in the right feature folder.
5. Respect MediatR pipeline ordering: Logging → Validation → Authorization → Handler.
6. Use `Api/AppSettingsKeys.cs` for configuration keys; do not add duplicate keys.
7. Never commit secrets. Use environment variables or .NET user-secrets in `Api`.
8. When changing DI or middleware, inspect `Api/Program.cs` and `Api/Startup/*` and run full build + tests.

Quick commands cheat-sheet
- `build.cmd` — full repo build (Windows)
- `powershell -ExecutionPolicy ByPass -NoProfile -File build.ps1` — explicit PowerShell bootstrap
- `./build.sh` — Linux/macOS/WSL
- `dotnet run --project Api/Api.csproj --no-build --urls "http://localhost:5000"` — run API
- `dotnet run --project Db/Db.csproj` — start local DB helper
- `dotnet test Tests/Tests.csproj` — run unit tests
- `dotnet test E2ETests/E2ETests.csproj` — run E2E tests

PR checklist (before opening PR)
- Did you run `build.cmd` (or `./build.sh`)?
- Do all unit tests pass locally?
- Do changed API contracts have updated tests?
- Did you avoid committing secrets?
- Did you follow vertical-slice layout and update DI/Startup thoughtfully?

Where to learn more
- `AGENTS.md` — longer agent guidance in this repo. See top-level README for general project context.

If anything in this file is out-of-date, search the repo for the authoritative file (e.g. `Program.cs`, `Build/Build.cs`, `AppSettingsKeys.cs`) and update this document.

