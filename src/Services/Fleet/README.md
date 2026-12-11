# Fleet

Owns the vehicles and their status. Formerly the Vehicles API.

## Projects

| Project | Content |
|---|---|
| `Rotamo.Fleet.Domain` | Entities, enums and the repository contract |
| `Rotamo.Fleet.Application` | CQRS with Mediator: `Commands` and `Queries`, with FluentValidation validators |
| `Rotamo.Fleet.Infrastructure.Data` | EF Core context, mappings, repository and migrations |
| `Rotamo.Fleet.API` | HTTP endpoints, on port 5102 |
| `Rotamo.Fleet.Tests` | Unit tests of the vehicle and endpoint tests against a SQL Server container |

## Vehicle states

A vehicle is created `Available`. Its status changes only through the methods of `Vehicle`; any other combination is
refused with a `BusinessException` (409).

| Method | From | To |
|---|---|---|
| `Reserve` | `Available` | `Reserved` |
| `ConfirmRide` | `Reserved` | `InRide` |
| `Release` | `Reserved`, `InRide` | `Available` |
| `PutInMaintenance` | `Available`, `Unavailable` | `Maintenance` |
| `MarkUnavailable` | `Available` | `Unavailable` |
| `Activate` | `Maintenance`, `Unavailable` | `Available` |

No endpoint calls these methods yet: reservations and the operator actions come in
[#15](https://github.com/leomarcamargo/rotamo/issues/15), and Rides starts using them in
[#18](https://github.com/leomarcamargo/rotamo/issues/18).

## Endpoints

| Method | Route | Errors |
|---|---|---|
| `GET` | `/vehicles` | |
| `GET` | `/vehicles/{id}` | 404 |
| `GET` | `/vehicles/{id}/status` | 404 |
| `POST` | `/vehicles` | 400 (plate empty or over 15 characters, model empty or over 100 characters, category or energy type missing or unknown), 409 (plate already registered) |

The category is `Economy`, `Comfort` or `Premium`; the energy type is `Electric` or `Combustion`.

Errors are returned as ProblemDetails; a 400 from validation lists the errors by field.

## Database

`fleet-db`, accessed with the `fleet` login. A local database that holds vehicles from before the
`AddVehicleStateMachine` migration has to be
[recreated](../../../docs/runbook/local-dev.md#recreate-one-database). `Rotamo.Setup` applies the migrations; the API
never does. To add one:

```shell
dotnet ef migrations add <Name> --project src/Services/Fleet/Rotamo.Fleet.Infrastructure.Data --startup-project src/Services/Fleet/Rotamo.Fleet.Infrastructure.Data --output-dir Migrations
```

## Run

Docker must be running. The `fleet` profile starts only Fleet and the infrastructure it needs:

```shell
aspire run -- --profile fleet
```

In Visual Studio, open `Rotamo.Fleet.slnx` and choose the `fleet` startup profile. Details in
[local development](../../../docs/runbook/local-dev.md#run-profiles).

## Tests

Docker must be running.

```shell
dotnet test --solution src/Services/Fleet/Rotamo.Fleet.slnx
```
