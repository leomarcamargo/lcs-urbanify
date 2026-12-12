# Rides

Owns the life cycle of a ride: start, finish and cancel.

A `Ride` is a state machine: `Pending`, `InProgress`, `Finished`, `Cancelled` and `Failed`. Only `Pending` and
`InProgress` rides are active. The database guarantees the single-active-ride rule: filtered unique indexes on
`VehicleId` and on `RiderId` (`WHERE Status IN ('Pending', 'InProgress')`) reject a second active ride, and a
`rowversion` rejects two requests that change the same ride. Both become a 409.

## Projects

| Project | Content |
|---|---|
| `Rotamo.Rides.Domain` | Entities, enums and the repository contract |
| `Rotamo.Rides.Application` | CQRS with Mediator: `Commands` and `Queries`, with FluentValidation validators, and the Fleet client contract |
| `Rotamo.Rides.Infrastructure.Data` | EF Core context, mappings, repository and migrations |
| `Rotamo.Rides.API` | HTTP endpoints, on port 5103, and the Fleet HTTP client |
| `Rotamo.Rides.Tests` | State machine tests, database constraint tests and endpoint tests against SQL Server and Redis containers, with a fake Fleet |

## Endpoints

| Method | Route | Errors |
|---|---|---|
| `GET` | `/rides` | |
| `GET` | `/rides/{id}` | 404 |
| `GET` | `/rides/vehicle/{vehicleId}` | |
| `POST` | `/rides` (header `X-Rider-Id`) | 400 (no vehicle id or rider id), 404 (unknown vehicle), 409 (vehicle not available, vehicle or rider with an active ride, or a start for the same vehicle or rider in progress) |
| `PATCH` | `/rides/{id}/finish` | 404, 409 (ride not in progress, or changed at the same time) |
| `PATCH` | `/rides/{id}/cancel` | 404, 409 (ride not active, or changed at the same time) |

Errors are returned as ProblemDetails; a 400 from validation lists the errors by field.

## Dependencies

- **Fleet** (HTTP): reads the vehicle status, and the latest telemetry that finish records on the ride. Rides does not change it until
  [#18](https://github.com/leomarcamargo/rotamo/issues/18) reserves and releases vehicles.
- **Redis**: a start takes `rides:lock:vehicle:{id}` and then `rides:lock:rider:{id}`, always in that order, with a short
  timeout (`RideLocks:AcquireTimeout`, 500 ms by default). A start that cannot get a lock answers 409, and a start that
  loses a lock midway is cancelled with 409. The locks only serialize: the database holds the rule when a lock is
  missing ([ADR 0012](../../../docs/adr/0012-single-active-ride-with-database-constraints-and-redis-lock.md)).

## Database

`rides-db`, accessed with the `rides` login. `Rotamo.Setup` applies the migrations; the API never does. To add one:

```shell
dotnet ef migrations add <Name> --project src/Services/Rides/Rotamo.Rides.Infrastructure.Data --startup-project src/Services/Rides/Rotamo.Rides.Infrastructure.Data --output-dir Migrations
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
