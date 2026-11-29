---
applyTo: "Api/**"
---
# Eir REST API Standards

These standards apply to every API endpoint and action. Follow them alongside the [API coding standards](api-coding-standards.instructions.md) and [OpenAPI standards](openapi-standards.instructions.md). The API's actual behavior is the source of truth: document the status codes an endpoint can return, and keep implementation and documentation consistent.

## Permission sets

Every endpoint must have an explicit permission set. Anonymous access is an intentional exception and should be used very rarely.

| Set | Requirements |
|---|---|
| **Anonymous** | Anyone can access. Use only when the endpoint is intentionally public. |
| **Practitioner** | The user must be logged in and have access to the tenant. For profile/patient data, also verify that the user has **All Groups** access or explicit access to the group the profile belongs to. |
| **Profile** | The user must be logged in, be assigned one or more profiles/patients, and be assigned the specific profile/patient they are trying to access. |

A **user** is the caller making the HTTP request, typically an Auth0 user. Authentication alone does not grant tenant, profile, or patient access.

## HTTP status codes

Choose the status that describes why the request succeeded or failed. In particular, distinguish malformed request structure (`400`), payload validation (`422`), and a business-rule conflict with current system state (`409`).

| Status | Use when | Example |
|---|---|---|
| `200 OK` | A request succeeds and returns a response body. | Successfully retrieve a program. Return an empty collection with `200`, not `204`. |
| `201 Created` | A request successfully creates a resource. | Successfully create a new program. |
| `202 Accepted` | An asynchronous command has been accepted for processing. | An asynchronous `DELETE`, `POST`, or `PUT`. Do not use `204` to describe work that has only been accepted. |
| `204 No Content` | A synchronous request succeeds and there is no response body. | Always use for a successful synchronous `DELETE`; also use for a synchronous `POST` or `PUT` that returns no data. Do not use for an empty `GET` result. An asynchronous delete returns `202` instead. |
| `400 Bad Request` | The request is structurally invalid or cannot be parsed. | Malformed JSON, or a request body missing required structural properties. |
| `401 Unauthorized` | The caller is not authenticated. | The user is not logged in. |
| `403 Forbidden` | The caller is authenticated but lacks permission to access the requested data or perform the action. | The user cannot access the tenant, profile, or patient. Do not use `404` to conceal an authorization failure. |
| `404 Not Found` | No resource exists at the requested URL. | Retrieve `/patient/1234` when patient `1234` does not exist. This is not the response for an existing resource the caller is forbidden to access. |
| `409 Conflict` | The request conflicts with current system state or a business rule. | An email address is already in use. |
| `422 Unprocessable Entity` | The request structure is valid, but its supplied values fail payload-dependent validation. | FluentValidation rejects an email address that does not meet complexity requirements. |
| `429 Too Many Requests` | A rate limit has been exceeded. | Eir APIs generally do not apply rate limits; some endpoints may forward this response from an external API, such as an invitation flow. |
| `500 Internal Server Error` | An unexpected failure occurred within this API and the caller cannot correct it by changing or resubmitting the request. | An unhandled internal server failure. |
| `502 Bad Gateway` | A downstream microservice call failed and this API cannot fulfill the request because of that failure. | The Athlete API returned a server error. |
| `504 Gateway Timeout` | A downstream service did not respond within the allowed time. | The Athlete API timed out. |

## Applying and documenting statuses

- Treat a malformed or incomplete request shape as `400`; treat validly structured input that fails payload-dependent validation as `422`.
- Use `409` only when the failure depends on current system state or a business rule, not for input-format or complexity validation.
- Use `403` for authenticated callers who lack tenant, profile, patient, or action permissions. Use `404` when the requested resource does not exist.
- For `GET` endpoints, return `200` with the appropriate empty value (such as an empty collection) when the URL is valid but the result is empty. Return `404` only when the requested resource itself does not exist.
- For synchronous operations, use `204` when successful and no response body is returned; use `202` when an asynchronous operation is only accepted for later processing.
- Declare every status the endpoint can actually return in its OpenAPI metadata. Include the correct response body type when one is returned, and do not document statuses the endpoint does not intentionally produce.
