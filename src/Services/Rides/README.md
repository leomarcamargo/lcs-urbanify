# Rides

Owns the life cycle of a ride: start, finish and cancel.

## Projects

| Project | Content |
|---|---|
| `Rotamo.Rides.Domain` | Entities, enums and the repository contract |
| `Rotamo.Rides.Application` | CQRS with Mediator: `Commands` and `Queries`, with FluentValidation validators, and the Fleet client contract |
| `Rotamo.Rides.Infrastructure.Data` | EF Core context, mappings, repository and migrations |
| `Rotamo.Rides.API` | HTTP endpoints, on port 5103, and the Fleet HTTP client |
| `Rotamo.Rides.Tests` | Endpoint tests against SQL Server and Redis containers, with a fake Fleet |

## Endpoints

| Method | Route | Errors |
|---|---|---|
| `GET` | `/rides` | |
| `GET` | `/rides/{id}` | 404 |
| `GET` | `/rides/vehicle/{vehicleId}` | |
| `POST` | `/rides` | 400 (no vehicle id), 404 (unknown vehicle), 409 (vehicle not available or with a ride in progress) |
| `PATCH` | `/rides/{id}/finish` | 404, 409 (ride not in progress) |
| `PATCH` | `/rides/{id}/cancel` | 404, 409 (ride not in progress) |

Errors are returned as ProblemDetails; a 400 from validation lists the errors by field.

## Dependencies

- **Fleet** (HTTP): reads the vehicle status. Rides does not change it until
  [#18](https://github.com/leomarcamargo/rotamo/issues/18) reserves and releases vehicles.
- **Redis**: the `rides:lock:vehicle:{id}` lock serializes concurrent starts on one vehicle.

## Database

`rides-db`, accessed with the `rides` login. `Rotamo.Setup` applies the migrations; the API never does. To add one:

```shell
dotnet ef migrations add <Name> --project src/Services/Rides/src/Rotamo.Rides.Infrastructure.Data --startup-project src/Services/Rides/src/Rotamo.Rides.Infrastructure.Data --output-dir Migrations
```

## Run

Docker must be running. The `rides` profile starts Rides, Fleet (which it calls) and the infrastructure they need:

```shell
aspire run -- --profile rides
```

In Visual Studio, open `Rotamo.Rides.slnx` and choose the `rides` startup profile. Details in
[local development](../../../docs/runbook/local-dev.md#run-profiles).

## Tests

Docker must be running.

```shell
dotnet test --solution src/Services/Rides/Rotamo.Rides.slnx
```
