# 0001. Layered architecture with DDD-style aggregates

- Status: Accepted

## Context

The challenge (see [DESAFIO.md](../../DESAFIO.md)) asks for a CRUD of people and cities and explicitly evaluates architecture, SOLID and REST. It shipped with an example layered template (`Example.*`). In the first version the Application layer referenced EF Core and the `DbContext` directly, so the "layers" were folders more than boundaries, and the services could not be tested without a database.

## Decision

Keep the layered structure, with dependencies pointing inwards:

- `Cadastro.Domain`: the `Pessoa` and `Cidade` aggregates, their rules, domain exceptions and the persistence abstractions they need (`IPessoaRepository`, `ICidadeRepository`, `IUnitOfWork`). No framework dependencies.
- `Cadastro.Application`: use-case services, request/response records and `NotFoundException`. Depends only on the domain (plus logging/DI abstractions).
- `Cadastro.Infra.Data`: EF Core `CadastroContext` (which is also the unit of work), Fluent API mappings, repositories and migrations.
- `Cadastro.Infra.CrossCutting.IoC`: the single place that wires Application and Infra.Data together.
- `Cadastro.Api`: controllers, error handling, OpenAPI and health checks. It references only the IoC project.

The API exchanges response records, never EF entities.

## Consequences

- Application services are unit tested with mocked repositories; EF Core is exercised by the integration tests.
- More projects and files than a single-project CRUD needs. For an API of this size that is a deliberate trade-off: the challenge evaluates the architecture, and the boundaries keep the domain rules in one place.
- Repositories are thin and aggregate-specific (no generic repository), so they expose only the queries the use cases need.
