# OnionCustomers

A small .NET 10 Web API in Onion Architecture. It exists to compare one change, "create a customer", with the same change in a vertical-slice solution ([slice-customers](https://github.com/chrisfildes/slice-customers)).

| Project | Layer | Depends on |
|---|---|---|
| `src/OnionCustomers.Domain` | Core: entities, domain errors, repository and unit-of-work interfaces | nothing |
| `src/OnionCustomers.Application` | Use cases: services, DTOs, validators | Domain |
| `src/OnionCustomers.Infrastructure` | EF Core: DbContext, configurations, repositories | Application, Domain |
| `src/OnionCustomers.Api` | ASP.NET Core controllers | Application, Infrastructure |

Each layer has a test project in `tests/`. The database schema is in `database/`.

## Build and test

```bash
dotnet build OnionCustomers.slnx
dotnet test --solution OnionCustomers.slnx
```

The connection string `ConnectionStrings:CustomersDb` is empty in `appsettings.json`. Set it with an environment variable (`ConnectionStrings__CustomersDb`) to run the API.
