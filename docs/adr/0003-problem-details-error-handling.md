# 0003. Centralized error handling with ProblemDetails

- Status: Accepted

## Context

Every controller action used to wrap its body in `try/catch`, translating `ArgumentException` into 400 and everything else into 500 with a custom `{ success, error }` body that included the raw exception message. A missing id returned a success status with an empty result (or a 500 from a null reference on update), and creating a person for a non-existent city surfaced as a database foreign key error (500).

## Decision

- Controllers contain no error handling. They call the service and return the result (`201 Created` with `Location` for POST, `204 No Content` for DELETE).
- A single `IExceptionHandler` (`ApiExceptionHandler`) maps exceptions to [RFC 9457](https://www.rfc-editor.org/rfc/rfc9457) ProblemDetails:
  - `DomainException` and subclasses → 400, with the rule message as `detail`;
  - `NotFoundException` → 404;
  - anything else → 500 with a generic title and no exception details, logged at Error level.
- `AddProblemDetails` plus `UseStatusCodePages` give the same `application/problem+json` shape to model-validation errors and unmatched routes.
- Handled exceptions are logged at Warning level with structured fields (exception type, status, method, path).

## Consequences

- One response format for every error, which clients and OpenAPI can rely on.
- Internal exception messages never reach clients.
- Services signal outcomes with exceptions rather than result types. For a CRUD API this keeps the code short; a result type would be worth revisiting if failures became part of normal control flow.
