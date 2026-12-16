# 0004. SQLite in memory for API integration tests

- Status: Accepted

## Context

The integration tests should exercise the real HTTP pipeline, routing, serialization, error handling and EF Core mappings. Production uses SQL Server. Testcontainers would give the most faithful database, but it needs Docker, which is not available on every development machine, and it makes the test suite slower.

## Decision

`CadastroApiFactory` (a `WebApplicationFactory<Program>`) replaces the SQL Server `DbContext` registration with SQLite over an in-memory connection that stays open for the lifetime of the factory. The schema is created with `EnsureCreated`, and startup migrations are turned off through the `Database:ApplyMigrationsOnStartup` setting, because the migrations contain SQL Server specific SQL.

## Consequences

- `dotnet test` runs everywhere, including CI, with no Docker and no secrets.
- The SQL Server migrations themselves are not exercised by the tests. `dotnet ef migrations has-pending-model-changes` catches a model that drifted from the migrations, and `docker compose up` applies them against a real SQL Server.
- Provider differences (collation, SQL Server specific types) are not covered. If the API starts relying on SQL Server specific behaviour, add a Testcontainers-based suite for it.
