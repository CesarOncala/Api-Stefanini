# API Pessoas e Cidades: desafio técnico Stefanini

[![CI](https://github.com/CesarOncala/Api-Stefanini/actions/workflows/ci.yml/badge.svg)](https://github.com/CesarOncala/Api-Stefanini/actions/workflows/ci.yml)
[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![License: MIT](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE)

> 🇺🇸 [English version below](#english).

Minha solução para o desafio técnico da Stefanini: um CRUD de **Pessoa** e **Cidade** em **ASP.NET Core** com arquitetura em camadas inspirada em **DDD**, **EF Core** e **SQL Server**. O enunciado original está em [DESAFIO.md](DESAFIO.md).

Entreguei a primeira versão em 2022, em .NET 6. Depois modernizei o projeto para mostrar como trabalho hoje: .NET 10, regras de domínio encapsuladas, erros padronizados com ProblemDetails, testes automatizados em três níveis, Docker corrigido e CI no GitHub Actions. As decisões estão registradas em [ADRs](docs/adr/README.md).

## Arquitetura

```mermaid
flowchart LR
    client([Cliente HTTP]) --> api

    subgraph api [Cadastro.Api]
        controllers[Controllers] --> handler[ApiExceptionHandler<br/>ProblemDetails]
    end

    api --> ioc[Cadastro.Infra.CrossCutting.IoC]
    ioc --> app[Cadastro.Application<br/>services e DTOs]
    ioc --> data[Cadastro.Infra.Data<br/>EF Core, repositórios, migrations]
    app --> domain[Cadastro.Domain<br/>agregados Pessoa e Cidade]
    data --> domain
    data --> db[(SQL Server)]
```

| Projeto | Responsabilidade |
|---|---|
| `Cadastro.Domain` | Agregados `Pessoa` e `Cidade`, regras de negócio, exceções de domínio e as interfaces de repositório e unit of work. Sem dependência de framework. |
| `Cadastro.Application` | Casos de uso (`PessoaService`, `CidadeService`), records de request/response e `NotFoundException`. Depende só do domínio. |
| `Cadastro.Infra.Data` | `CadastroContext` (EF Core), mapeamentos Fluent API, repositórios e migrations. |
| `Cadastro.Infra.CrossCutting.IoC` | Registro de dependências: o único ponto que conhece Application e Infra juntos. |
| `Cadastro.Api` | Controllers, tratamento de erros, OpenAPI/Swagger e health check. |

**Principais decisões** (detalhes nos [ADRs](docs/adr/README.md)):

- As entidades só são criadas e alteradas por `Create`/`Update`, que validam tudo antes de mudar o estado: CPF válido (guardado só com dígitos), idade maior que zero, cidade existente, UF brasileira válida e tamanho dos nomes. Não existe entidade em estado inválido.
- Os controllers não têm `try/catch`. Um `IExceptionHandler` converte `DomainException` em **400**, `NotFoundException` em **404** e qualquer outro erro em **500**, sempre no formato [ProblemDetails](https://www.rfc-editor.org/rfc/rfc9457) e sem expor a mensagem interna.
- A API nunca expõe entidades do EF: cada operação devolve um record de resposta.
- As migrations são aplicadas na subida da API (dá para desligar com `Database:ApplyMigrationsOnStartup=false`).
- Logs estruturados com `LoggerMessage`. Fora do ambiente de desenvolvimento, o console sai em JSON.

## Endpoints

| Método | Rota | Descrição | Sucesso | Erros |
|---|---|---|---|---|
| `GET` | `/api/Cidade` | Lista as cidades | 200 | |
| `GET` | `/api/Cidade/{id}` | Cidade com as pessoas que moram nela | 200 | 404 |
| `POST` | `/api/Cidade` | Cria uma cidade | 201 + `Location` | 400 |
| `PUT` | `/api/Cidade/{id}` | Altera uma cidade | 200 | 400, 404 |
| `DELETE` | `/api/Cidade/{id}` | Exclui a cidade e, em cascata, as pessoas dela | 204 | 404 |
| `GET` | `/api/Pessoa` | Lista as pessoas com a cidade | 200 | |
| `GET` | `/api/Pessoa/{id}` | Pessoa por id | 200 | 404 |
| `POST` | `/api/Pessoa` | Cria uma pessoa | 201 + `Location` | 400 |
| `PUT` | `/api/Pessoa/{id}` | Altera uma pessoa (pode trocar a cidade) | 200 | 400, 404 |
| `DELETE` | `/api/Pessoa/{id}` | Exclui uma pessoa | 204 | 404 |
| `GET` | `/health` | Saúde da API e da conexão com o banco | 200 / 503 | |

Exemplo:

```http
POST /api/Pessoa
Content-Type: application/json

{ "nome": "Maria Silva", "cpf": "529.982.247-25", "idade": 30, "cidadeId": 1 }
```

```http
HTTP/1.1 201 Created
Location: http://localhost:5194/api/Pessoa/1

{ "id": 1, "nome": "Maria Silva", "cpf": "52998224725", "idade": 30, "cidade": { "id": 1, "nome": "Campinas", "uf": "SP" } }
```

Com um CPF inválido:

```http
HTTP/1.1 400 Bad Request
Content-Type: application/problem+json

{ "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1", "title": "Regra de negócio violada.", "status": 400, "detail": "CPF inválido.", "traceId": "..." }
```

## Como rodar

Pré-requisito: [.NET 10 SDK](https://dotnet.microsoft.com/download).

### Com `dotnet run` (LocalDB ou SQL Server)

A connection string padrão aponta para o LocalDB, que vem com o Visual Studio no Windows:

```powershell
dotnet run --project src/Cadastro.Api
```

Para usar outro SQL Server, sobrescreva a connection string sem editar o `appsettings.json`:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=Cadastro;User Id=sa;Password=<senha>;TrustServerCertificate=True" --project src/Cadastro.Api
```

O banco é criado pelas migrations na subida. Swagger UI em <http://localhost:5194/swagger> e health check em <http://localhost:5194/health>.

### Com Docker Compose

```bash
cp .env.example .env   # defina uma senha forte em MSSQL_SA_PASSWORD
docker compose up --build
```

Sobe o SQL Server 2022 (porta `5434` no host, como pede o desafio) e a API em <http://localhost:8080/swagger>. A API só inicia depois que o banco fica saudável. O `.env` fica fora do Git.

## Testes

```bash
dotnet test
```

| Projeto | O que cobre |
|---|---|
| `tests/Cadastro.Domain.Tests` | Validação de CPF e regras de criação e alteração de `Pessoa` e `Cidade`. |
| `tests/Cadastro.Application.Tests` | Services com repositórios mockados (NSubstitute): 404, entrada inválida nunca é salva, troca de cidade. |
| `tests/Cadastro.Api.IntegrationTests` | A API real em memória com `WebApplicationFactory` e SQLite em memória no lugar do SQL Server: status codes, `Location`, ProblemDetails, exclusão em cascata e `/health`. Não precisa de Docker. |

Ferramentas: xUnit v3 sobre Microsoft.Testing.Platform, Shouldly, NSubstitute e coverlet. Para gerar o relatório de cobertura localmente:

```bash
dotnet tool restore
dotnet test --coverlet --coverlet-output-format cobertura --results-directory TestResults
dotnet reportgenerator -reports:"TestResults/**/*.cobertura.*.xml" -targetdir:coverage-report -reporttypes:HtmlInline
```

O CI ([`.github/workflows/ci.yml`](.github/workflows/ci.yml)) compila em Release com warnings tratados como erro, roda os testes com cobertura (o relatório fica nos artefatos do run) e faz o `docker build` da imagem.

### Migrations

```bash
dotnet tool restore
dotnet ef migrations add <Nome> --project src/Cadastro.Infra.Data
```

## Tecnologias

.NET 10 · ASP.NET Core · EF Core 10 · SQL Server · OpenAPI + Swagger UI · xUnit v3 · Shouldly · NSubstitute · coverlet · Docker Compose · GitHub Actions

## Licença

[MIT](LICENSE)

---

## English

My solution to a Stefanini technical challenge: a CRUD API for **people** (`Pessoa`) and **cities** (`Cidade`) built with **ASP.NET Core**, a layered **DDD-inspired** architecture, **EF Core** and **SQL Server**. The original challenge statement (in Portuguese) is in [DESAFIO.md](DESAFIO.md).

I delivered the first version in 2022 on .NET 6 and later modernized it to show how I work today: .NET 10, encapsulated domain rules, consistent ProblemDetails errors, tests at three levels, a working Docker setup and GitHub Actions CI. The reasoning behind the main choices is recorded in [ADRs](docs/adr/README.md).

### Architecture

The diagram above shows the project dependencies:

- `Cadastro.Domain`: the aggregates, business rules, domain exceptions and repository/unit-of-work interfaces. No framework dependencies.
- `Cadastro.Application`: use-case services and request/response records. Depends only on the domain.
- `Cadastro.Infra.Data`: persistence with EF Core (context, mappings, repositories, migrations).
- `Cadastro.Infra.CrossCutting.IoC`: dependency registration for the layers above.
- `Cadastro.Api`: controllers, error handling, OpenAPI/Swagger and the health check.

Key decisions:

- Entities are created and changed only through `Create`/`Update`, which validate everything before mutating state: a valid CPF (Brazilian taxpayer id, stored as digits only), a positive age, an existing city, a valid Brazilian state (UF) and name lengths that fit the columns.
- Controllers have no `try/catch`. One `IExceptionHandler` maps `DomainException` to **400**, `NotFoundException` to **404** and anything else to **500**, always as [ProblemDetails](https://www.rfc-editor.org/rfc/rfc9457) and without leaking internal messages.
- The API returns response records, never EF entities. Migrations run at startup unless `Database:ApplyMigrationsOnStartup=false`.
- Structured logging with `LoggerMessage`; console logs are JSON outside Development.

### Endpoints

The routes are in the table above: `GET`/`POST /api/Cidade`, `GET`/`PUT`/`DELETE /api/Cidade/{id}`, the same for `/api/Pessoa`, and `GET /health`. POST returns `201` with a `Location` header, DELETE returns `204`, unknown ids return `404` and rule violations return `400`. Deleting a city also deletes its people (cascade).

### Running

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

- **`dotnet run`**: `dotnet run --project src/Cadastro.Api` uses LocalDB by default. To use another SQL Server, run `dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<connection string>" --project src/Cadastro.Api`. Swagger UI: <http://localhost:5194/swagger>.
- **Docker Compose**: `cp .env.example .env`, set a strong `MSSQL_SA_PASSWORD`, then `docker compose up --build`. SQL Server 2022 listens on host port `5434` and the API on <http://localhost:8080/swagger>.

### Tests

`dotnet test` runs three suites: domain unit tests, application service tests with NSubstitute mocks, and API integration tests that boot the real app with `WebApplicationFactory` on an in-memory SQLite database, so no Docker is needed. Tooling: xUnit v3 on Microsoft.Testing.Platform, Shouldly, NSubstitute and coverlet. CI builds in Release with warnings as errors, runs the tests with coverage (the HTML report is uploaded as a run artifact) and builds the Docker image.

### License

[MIT](LICENSE)
