---
applyTo: "Api/**"
---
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