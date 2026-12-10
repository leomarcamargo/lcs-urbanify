# Fleet

Owns the vehicles and their status. Formerly the Vehicles API.

## Projects

| Project | Content |
|---|---|
| `Rotamo.Fleet.Domain` | Entities, enums and the repository contract |
| `Rotamo.Fleet.Application` | CQRS with Mediator: `Commands` and `Queries`, with FluentValidation validators |
| `Rotamo.Fleet.Infrastructure.Data` | EF Core context, mappings, repository and migrations |
| `Rotamo.Fleet.API` | HTTP endpoints, on port 5102 |
| `Rotamo.Fleet.Tests` | Endpoint tests against a SQL Server container |

## Endpoints

| Method | Route | Errors |
|---|---|---|
| `GET` | `/vehicles` | |
| `GET` | `/vehicles/{id}` | 404 |
| `GET` | `/vehicles/{id}/status` | 404 |
| `POST` | `/vehicles` | 400 (plate empty or over 15 characters, unknown status), 409 (plate already registered) |
| `PATCH` | `/vehicles/{id}/status` | 400 (unknown status), 404 |

Errors are returned as ProblemDetails; a 400 from validation lists the errors by field.

## Database

`fleet-db`, accessed with the `fleet` login. `Rotamo.Setup` applies the migrations; the API never does. To add one:

```powershell
dotnet ef migrations add <Name> --project src/Services/Fleet/src/Rotamo.Fleet.Infrastructure.Data --startup-project src/Services/Fleet/src/Rotamo.Fleet.Infrastructure.Data --output-dir Migrations
```

## Run

Docker must be running. The `fleet` profile starts only Fleet and the infrastructure it needs:

```powershell
aspire run -- --profile fleet
```

In Visual Studio, open `Rotamo.Fleet.slnx` and choose the `fleet` startup profile. Details in
[local development](../../../docs/runbook/local-dev.md#run-profiles).

## Tests

Docker must be running.

```powershell
dotnet test --solution src/Services/Fleet/Rotamo.Fleet.slnx
```
