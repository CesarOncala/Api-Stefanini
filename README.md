# API Pessoas e Cidades: desafio técnico Stefanini

Minha solução para o desafio técnico da Stefanini: um CRUD de **Pessoa** e **Cidade** em **.NET 6** com arquitetura em camadas inspirada em **DDD**, **EF Core**, **SQL Server**, migrations e Swagger.

O enunciado original está em [DESAFIO.md](DESAFIO.md).

> 🇺🇸 English version below.

## Arquitetura

```
src/
├── Example.API                     → Controllers, tratamento de erros (BaseController), Swagger
├── Example.Application             → Services, Requests/Responses (DTOs) por caso de uso
├── Example.Domain                  → Entidades (agregados Pessoa e Cidade) e regras de validação
├── Example.Infra.Data              → DbContext, mapeamentos Fluent API, migrations
└── Example.Infra.CrossCutting.IoC  → Registro da injeção de dependência
```

**Decisões:**
- As entidades se criam e se alteram por métodos de fábrica (`Pessoa.Create`, `pessoa.Update`) que **validam as regras de domínio**: CPF válido, idade, cidade obrigatória e UF. Assim não existe objeto em estado inválido.
- As exceções de domínio (`InvalidCPFException`, `InvalidIdadeException`) viram **400 Bad Request** no `BaseController`. Erros inesperados viram **500**, sempre com o mesmo formato de resposta.
- Cada operação tem seu próprio Request/Response, então a API não expõe as entidades.
- As migrations são aplicadas automaticamente quando a API sobe (`Database.Migrate()`).

## Endpoints

| Recurso | Rotas |
|---|---|
| Pessoa | `POST /api/Pessoa` · `GET /api/Pessoa` · `GET /api/Pessoa/{id}` · `PUT /api/Pessoa/{id}` · `DELETE /api/Pessoa/{id}` |
| Cidade | `POST /api/Cidade` · `GET /api/Cidade` · `GET /api/Cidade/{id}` · `PUT /api/Cidade/{id}` · `DELETE /api/Cidade/{id}` |

## Como rodar

Pré-requisitos: .NET 6 SDK e SQL Server.

1. Ajuste `ConnectionStrings:DefaultConnection` em `src/Example.API/appsettings.json`.
2. Rode a API. O banco é criado pelas migrations:

```powershell
dotnet run --project src/Example.API
```

3. Abra o Swagger em `/swagger`.

## Tecnologias

.NET 6 · ASP.NET Core Web API · EF Core · SQL Server · Swagger · Docker Compose

---

## 🇺🇸 English

My solution to a Stefanini technical challenge: a **.NET 6** CRUD API for **People** and **Cities** with a layered, **DDD-inspired** architecture (API / Application / Domain / Infra.Data / IoC), **EF Core + SQL Server**, auto-applied migrations and Swagger.

Domain entities validate themselves in factory and update methods (valid CPF, age, city, state). Domain errors map to `400` and unexpected errors to `500` with a consistent response body. Set the connection string in `src/Example.API/appsettings.json` and run `dotnet run --project src/Example.API`. The original challenge statement is in [DESAFIO.md](DESAFIO.md).
