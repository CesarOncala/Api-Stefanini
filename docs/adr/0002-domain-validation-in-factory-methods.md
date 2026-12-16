# 0002. Validate business rules inside the entities

- Status: Accepted

## Context

The rules are simple but real: a valid CPF, a positive age, a city that exists, a valid Brazilian state (UF), and names that fit their columns. They could live in request validators (FluentValidation, data annotations), in the services, or in the entities.

Validating only at the edge lets other code paths create invalid entities, and duplicating the rules in two places lets them drift.

## Decision

Entities are created and changed only through `Pessoa.Create`/`Update` and `Cidade.Create`/`Update`. Setters are private, and these methods validate every argument before assigning anything, throwing a `DomainException` (or `InvalidCpfException`/`InvalidIdadeException`) when a rule is broken. Values are normalized on the way in (CPF stored as 11 digits, UF upper case, names trimmed).

Request DTOs carry no business validation. Only structural problems (missing fields, wrong JSON types) are rejected by ASP.NET Core model validation, through the non-nullable reference types of the request records.

FluentValidation was considered and not adopted: it would duplicate the domain rules for no gain at this size.

## Consequences

- An invalid `Pessoa` or `Cidade` cannot exist in memory, whatever the caller.
- The rules are covered by fast unit tests with no mocks (`tests/Cadastro.Domain.Tests`).
- A request reports the first broken rule, not all of them at once. Acceptable here; if aggregated validation errors become a requirement, a validator at the edge can be added in front of the domain checks.
