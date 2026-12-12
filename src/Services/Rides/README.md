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
| `Rotamo.Rides.Application` | CQRS with Mediator: `Commands` and `Queries`, with FluentValidation validators, the services that release vehicles and locks, and `Clients/Fleet`, the interface and the HTTP client of the Fleet API |
| `Rotamo.Rides.Infrastructure.Data` | EF Core context, mappings, repository and migrations |
| `Rotamo.Rides.API` | HTTP endpoints, on port 5103, and the composition in `Program.cs` |
| `Rotamo.Rides.UnitTests` | State machine, handler, lock and service tests with in-memory fakes; no Docker needed |
| `Rotamo.Rides.IntegrationTests` | Database constraint, endpoint and concurrency tests (parallel starts, with and without Redis) against SQL Server and Redis containers, with a fake Fleet |
| `Rotamo.Rides.TestSupport` | The lock fakes shared by both test projects |

## Endpoints

| Method | Route | Errors |
|---|---|---|
| `GET` | `/api/v1/rides?status=&page=&pageSize=` (header `X-Rider-Id`) | 400 (no rider id, invalid status or page) |
| `GET` | `/api/v1/rides/{id}` (header `X-Rider-Id`) | 400 (no rider id), 404 (also a ride of another rider) |
| `GET` | `/api/v1/rides/vehicle/{vehicleId}` (header `X-Rider-Id`) | 400 (no rider id) |
| `POST` | `/api/v1/rides` (header `X-Rider-Id`) | 400 (no vehicle id or rider id), 404 (unknown vehicle), 409 (vehicle not available, vehicle or rider with an active ride, or a start for the same vehicle or rider in progress) |
| `PATCH` | `/api/v1/rides/{id}/finish` (header `X-Rider-Id`) | 400 (no rider id), 404 (also a ride of another rider), 409 (ride not in progress, or changed at the same time) |
| `PATCH` | `/api/v1/rides/{id}/cancel` (header `X-Rider-Id`) | 400 (no rider id), 404 (also a ride of another rider), 409 (ride not active, or changed at the same time) |

The list returns the rides of the rider in `X-Rider-Id`, the most recent first, 20 per page by default and 100 at most.

Errors are returned as ProblemDetails; a 400 from validation lists the errors by field.

## Dependencies

- **Fleet** (HTTP): a start reserves the vehicle (`POST .../reservations`, with the ride id as `Idempotency-Key`, never retried
  automatically) and confirms the reservation before the ride is stored. If anything fails after the reservation, the
  vehicle is released (`DELETE .../reservations/{rideId}`, up to three attempts), unless the database shows that the ride
  was stored. Finish and cancel release the vehicle after the ride is saved; a failed release is logged and does not
  undo the ride, but a confirmed reservation does not expire, so that vehicle stays in a ride in Fleet until it is
  released again.
  Finish also reads the latest telemetry.
- **Redis**: a start takes `rides:lock:vehicle:{id}` and then `rides:lock:rider:{id}`, always in that order, with a short
  timeout (`RideLocks:AcquireTimeout`, 500 ms by default). A start that cannot get a lock answers 409, and a start that
  loses a lock midway is cancelled with 409. The locks only serialize: the database holds the rule when a lock is
  missing ([ADR 0012](../../../docs/adr/0012-single-active-ride-with-database-constraints-and-redis-lock.md)).
  When Redis itself fails, the start goes on without locks and logs a warning, and the database alone keeps the rule
  ([ADR 0016](../../../docs/adr/0016-start-rides-without-locks-when-redis-fails.md)).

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
