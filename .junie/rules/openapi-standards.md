# Swagger / OpenAPI Standards

Purpose: ensure every API endpoint produces accurate, complete, consumer-friendly Swagger/OpenAPI documentation that matches runtime behavior.

These rules apply to all HTTP endpoints and should be followed alongside the API coding standards, testing standards, and documentation standards.

---

## Core principles

- **Code is the source of truth**, but OpenAPI metadata must make that truth explicit.
- **Swagger must describe actual behavior**: documented status codes, response bodies, content types, and parameters must match what the controller really returns.
- **Prefer explicit metadata over inference** when it improves clarity or prevents ambiguity.
- **Design for consumers**: generated docs should help frontend developers, integrators, QA, support, and generated-client users understand how to call the API safely.

---

## Required controller metadata

All API controllers should include:

- `[ApiController]`
- `[ResponseCache(CacheProfileName = "No")]`
- `[Produces("application/json")]` or `MediaTypeNames.Application.Json`
- a stable `[Route(...)]`

Example:

```csharp
[ApiController]
[ResponseCache(CacheProfileName = "No")]
[Produces(MediaTypeNames.Application.Json)]
[Route("v1/widgets")]
public class WidgetsController : MediatorController
```

### Content type rules

Use `[Consumes(...)]` when the request is not the default JSON body or when explicit request content types improve Swagger accuracy.

Examples:
- JSON body:
  ```csharp
  [Consumes(MediaTypeNames.Application.Json)]
  ```
- Multipart upload:
  ```csharp
  [Consumes(MediaTypeNames.Multipart.FormData)]
  ```

---

## Return type standards

### Prefer `ActionResult<TResponse>` for endpoints that return a body

Use `ActionResult<TResponse>` when:
- the success response includes a response body, and/or
- alternate HTTP outcomes like `BadRequest()`, `NotFound()`, `Forbid()`, `Conflict()`, or `CreatedAtAction()` may occur.

```csharp
public async Task<ActionResult<GetWidgetResponse>> GetWidget(Guid widgetId, CancellationToken cancellationToken)
```

### Prefer `ActionResult` for endpoints with no success body

Use `ActionResult` when the successful outcome returns no body, such as:
- `204 No Content`
- `201 Created` with location header only
- status-only command endpoints

```csharp
public async Task<ActionResult> UpdateWidget(Guid widgetId, UpdateWidgetRequest request, CancellationToken cancellationToken)
```

### Avoid `IActionResult` for normal API endpoints

Do not use `IActionResult` unless there is a specific reason to hide the response shape. Prefer:
- `ActionResult<T>` for typed responses
- `ActionResult` for untyped status-only responses

`ActionResult<T>` produces stronger OpenAPI documentation and clearer controller contracts.

---

## Response documentation requirements

Every endpoint must declare all expected success and error responses with `ProducesResponseType`.

### Success responses with bodies must declare the body type explicitly

Use the typed `ProducesResponseType` overload for success responses that return a body.

```csharp
[ProducesResponseType(typeof(GetWidgetResponse), StatusCodes.Status200OK)]
```

### Success responses without bodies should declare status only

```csharp
[ProducesResponseType(StatusCodes.Status204NoContent)]
```

### Create operations

For create endpoints:
- prefer `201 Created`
- use `CreatedAtAction(...)` or `CreatedAtRoute(...)` when there is a canonical retrieval endpoint
- document the response type if a body is returned

Examples:

```csharp
[ProducesResponseType(typeof(CreateWidgetResponse), StatusCodes.Status201Created)]
```

or, for location-header-only creation:

```csharp
[ProducesResponseType(StatusCodes.Status201Created)]
```

### Required rule: documented status codes must match actual returned status codes

If the action can return `Forbid()`, document `403`.
If the action can return `NotFound()`, document `404`.
If the action can return `Conflict(...)`, document `409`.

Do not document statuses that the endpoint never returns intentionally.

---

## Minimum documented statuses

Document all statuses that are realistically part of the public contract.

Typical expectations:

### GET by id
- `200 OK`
- `400 Bad Request` for malformed or structurally invalid route/query inputs; `422 Unprocessable Entity` for payload-dependent validation failures
- `401 Unauthorized` if authorization is required
- `403 Forbidden` if authorization can fail after authentication
- `404 Not Found` if the resource may not exist

### List/query endpoints
- `200 OK`
- `400 Bad Request` for malformed or structurally invalid query inputs; `422 Unprocessable Entity` for payload-dependent validation failures
- `401 Unauthorized` when auth is required
- `403 Forbidden` when access checks apply

### POST create endpoints
- `201 Created`
- `400 Bad Request` for malformed or structurally invalid requests; `422 Unprocessable Entity` for payload-dependent validation failures
- `401 Unauthorized` when auth is required
- `403 Forbidden`
- `404 Not Found` if dependent resource lookup can fail
- `409 Conflict` for uniqueness/concurrency/domain conflicts
- `422 Unprocessable Entity` for domain rule failures when used by the API

### PUT/PATCH/DELETE endpoints
- `204 No Content` or other actual success code
- `400 Bad Request` for malformed or structurally invalid requests; `422 Unprocessable Entity` for payload-dependent validation failures
- `401 Unauthorized` when auth is required
- `403 Forbidden`
- `404 Not Found` when target resources may not exist
- `409 Conflict` / `422 Unprocessable Entity` when applicable

---

## Response semantics conventions

Use these conventions unless there is a documented exception.

### Collection endpoints
Return `200 OK` with an empty collection, not `204 No Content`.

Preferred:
```json
[]
```

Avoid using `204` for empty lists because it complicates clients and weakens schema consistency.

### Delete endpoints
Prefer `204 No Content` on successful delete when no body is returned.

### Update endpoints
Prefer `204 No Content` when no updated resource body is returned.

### Create endpoints
Prefer `201 Created` over `200 OK` when a resource has been created.

If a create endpoint intentionally returns `200 OK` because no resource creation contract exists, explain why in code comments or XML remarks.

---

## Error response documentation

Swagger should make error behavior understandable.

### Standard error contract

If the API uses a shared error response shape (for example `ProblemDetails` or a custom error DTO), document that response type consistently:

```csharp
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
```

If a different error shape is used for specific endpoints, document that specific type explicitly.

### Validation errors

Document the status that matches the validation failure. Use `400` when the request cannot be parsed or has an invalid structure (for example, malformed JSON or missing required structural properties). Use `422` when a structurally valid payload fails payload-dependent validation, including FluentValidation.

For `400` responses containing ASP.NET Core validation details:
```csharp
[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
```

For `422`, document the response body type used by the endpoint, if it returns one:
```csharp
[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status422UnprocessableEntity)]
```

### Domain conflicts and rule failures

If the endpoint can return:
- `409 Conflict`
- `422 Unprocessable Entity`

document both the status and the response body shape when one exists.

---

## XML documentation requirements

The repository includes XML comments in Swagger generation, so XML docs are part of the API contract.

### Every public endpoint must have a `<summary>`

```csharp
/// <summary>
/// Retrieves a widget by id.
/// </summary>
```

### Add `<param>` docs for non-obvious parameters

Required when the meaning is not obvious from the name alone, especially for:
- route ids
- tenant/context identifiers
- pagination parameters
- filters
- headers
- multipart uploads

```csharp
/// <param name="tenantId">The tenant that owns the widget.</param>
```

### Add `<remarks>` when behavior is non-trivial

Use `<remarks>` to explain:
- business semantics
- differences between `200` and `201`
- pagination behavior
- deprecated replacement endpoints
- auth or header requirements that may surprise consumers

### Keep summaries consumer-facing

Summaries and remarks should describe externally visible behavior, not internal implementation details like handlers, pipelines, or mapper names.

---

## Parameter binding clarity

Be explicit with binding sources when it improves readability or OpenAPI generation:

- `[FromRoute]`
- `[FromQuery]`
- `[FromBody]`
- `[FromHeader]`
- `[FromForm]`

Required for:
- non-trivial actions
- mixed-source parameters
- header-based context values
- multipart/form-data endpoints

Example:

```csharp
public async Task<ActionResult<ListWidgetsResponse>> ListWidgets(
    [FromQuery] Guid tenantId,
    [FromQuery] int? skip,
    [FromQuery] int? take,
    CancellationToken cancellationToken)
```

### Header parameters

If an endpoint requires a header such as tenant or context identifiers, make that explicit in:
- the parameter binding
- XML comments
- response/error documentation if missing headers cause failure

---

## DTO and schema standards

DTOs are part of the OpenAPI contract and should be designed for clear schema generation.

### Required rules

- Use `required` for non-nullable reference members where appropriate.
- Add XML doc comments to DTOs and important properties.
- Use endpoint-specific request/response DTOs rather than generic shared transport models.
- Keep enum definitions explicit and meaningful.
- Avoid leaking entity models into the public contract.

### Schema clarity

Ensure property names and types clearly communicate:
- whether a field is required
- whether a field is nullable
- whether a field is a UUID, timestamp, count, or enum
- whether a collection can be empty

### Examples

When supported by current tooling and useful to consumers, add request/response examples or example-oriented remarks. Prefer this for:
- multipart uploads
- complex filters
- nested request models
- unusual enum semantics

---

## Authorization and security documentation

Swagger UI may be read-only, but the OpenAPI contract must still communicate security expectations.

### Required rules

- Use endpoint-level `[Authorize(...)]`
- Document `401 Unauthorized` for secured endpoints unless the endpoint is intentionally inaccessible without authentication but cannot emit 401 in practice
- Document `403 Forbidden` when authenticated users may still be denied access
- Use XML remarks to explain non-obvious access rules, such as tenant or patient scoping

Example:
```csharp
[Authorize(Policy = AuthorizePolicyNames.Read)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
```

---

## Versioning and deprecation

### Versioned routes must remain clear in Swagger

Routes should clearly communicate the version, for example:
- `/v1/...`
- `/v2/...`
- `/v2019q3/...`

Avoid hidden version behavior that is not obvious from the route or API explorer output.

### Deprecated endpoints

For deprecated endpoints:
- mark them with `[Obsolete(...)]`
- explain the replacement in XML summary or remarks
- keep the replacement path exact and copyable

Example:

```csharp
/// <summary>
/// Obsolete. Use GET /v2/widgets instead.
/// </summary>
[Obsolete("Use `GET /v2/widgets` instead")]
```

Do not mark endpoints obsolete without telling consumers what to use instead.

---

## Examples of good patterns

### Query endpoint with typed response metadata

```csharp
/// <summary>
/// Retrieves a widget.
/// </summary>
/// <param name="widgetId">The widget identifier.</param>
/// <param name="cancellationToken">The cancellation token.</param>
[HttpGet("{widgetId:guid}")]
[Authorize(Policy = AuthorizePolicyNames.Read)]
[ProducesResponseType(typeof(GetWidgetResponse), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public async Task<ActionResult<GetWidgetResponse>> GetWidget(
    [FromRoute] Guid widgetId,
    CancellationToken cancellationToken)
```

### Create endpoint with `201 Created`

```csharp
/// <summary>
/// Creates a widget.
/// </summary>
/// <param name="request">The widget creation request.</param>
[HttpPost]
[Authorize(Policy = AuthorizePolicyNames.Create)]
[ProducesResponseType(typeof(CreateWidgetResponse), StatusCodes.Status201Created)]
[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
[ProducesResponseType(StatusCodes.Status409Conflict)]
public async Task<ActionResult<CreateWidgetResponse>> CreateWidget(
    [FromBody] CreateWidgetRequest request,
    CancellationToken cancellationToken)
```

### Status-only update endpoint

```csharp
/// <summary>
/// Updates a widget.
/// </summary>
[HttpPut("{widgetId:guid}")]
[Authorize(Policy = AuthorizePolicyNames.Update)]
[ProducesResponseType(StatusCodes.Status204NoContent)]
[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public async Task<ActionResult> UpdateWidget(
    [FromRoute] Guid widgetId,
    [FromBody] UpdateWidgetRequest request,
    CancellationToken cancellationToken)
```

---

## Review checklist

- [ ] Controller has `[ApiController]`, stable route, and `Produces(...)`
- [ ] Every public endpoint has XML `<summary>`
- [ ] Non-obvious parameters have XML `<param>` docs
- [ ] Non-trivial behavior is explained in `<remarks>`
- [ ] Return type is `ActionResult<T>` for body responses or `ActionResult` for status-only responses
- [ ] All actual success and error statuses are documented with `ProducesResponseType`
- [ ] Success responses with bodies use typed `ProducesResponseType(typeof(...), statusCode)`
- [ ] Secured endpoints document `401` and `403` where applicable
- [ ] Collection endpoints return `200` with empty collections, not `204`
- [ ] Create endpoints prefer `201 Created`
- [ ] Delete/update status-only endpoints prefer `204 No Content`
- [ ] Malformed or structurally invalid requests use `400`; payload-dependent validation failures use `422`, each with the correct response shape
- [ ] Deprecated endpoints identify the exact replacement route
- [ ] DTOs include XML docs and produce clear schemas

---

## Anti-patterns

❌ Returning `IActionResult` for ordinary typed API endpoints  
❌ Using `ActionResult` when a typed body contract should be explicit  
❌ Missing `ProducesResponseType` for real outcomes like `401`, `403`, `404`, `409`, or `422`  
❌ Documenting `200 OK` while returning `201 Created`, `204 No Content`, or `403 Forbidden` in practice  
❌ Returning `204 No Content` for empty collection GETs  
❌ Create endpoints returning `200 OK` without a clear reason  
❌ Missing XML summaries on public endpoints  
❌ Undocumented header requirements or binding sources  
❌ Deprecating endpoints without documenting the replacement  

---

## Definition of done for API documentation quality

An endpoint is complete when:

1. The action signature clearly communicates the response contract.
2. Swagger/OpenAPI accurately reflects all intended request and response behavior.
3. XML comments explain the endpoint in consumer-facing language.
4. Status codes and response shapes match real controller behavior.
5. A generated client or human consumer can understand how to call the endpoint without reading handler or service internals.
