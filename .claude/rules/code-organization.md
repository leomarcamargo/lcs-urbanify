---
paths:
  - "**/*.cs"
---

# C# organization and style

These are mandatory. `dotnet build` and `dotnet format` do not check most of them, so check by hand.

## Files and folders

- One type per file, named after the type. This includes nested types, small helpers and test fakes.
- Folders by role, always plural: `Options/`, `Extensions/`, `Enums/`, and one folder per responsibility for the rest.
  An interface goes in an `Abstractions/` folder inside the folder of its subject (`Services/Abstractions/`), not in
  one shared by unrelated subjects. A project whose interfaces all share one subject, such as a Domain project with its
  repository contracts, keeps a single `Abstractions/`.
- Nothing loose in a project root besides `Program.cs` and the project file.
- Logic that several handlers share and that needs dependencies (a client, a logger, a timeout) is a service: the
  interface in `Services/Abstractions/`, the class in `Services/`, registered in the project's `Add...` extension. `Extensions/`
  holds only service registration and helpers without dependencies, never a static method that takes a client or a
  logger on every call.
- The client of another service or provider lives in `Clients/<Api>/` of the Application (`Clients/Fleet/`): the
  interface, the implementation and `Models/` with the request and response types of that API. Handlers and services
  take the interface only, the API project registers the typed `HttpClient` in `Program.cs` and holds no client
  (ADR 0015). The `ClientIsolationTests` architecture test enforces it.
- Namespaces follow folders. Test projects mirror the folders of the code they test, with fakes in `Fakes/`.
- `Rotamo.Infrastructure.Core` is organized by subject (`Correlations/`, `Storages/`): contract, implementation and
  enums stay together.
- `Rotamo.AppHost` and `Rotamo.ServiceDefaults` are standard Aspire projects: do not reorganize them.
- Fix an older "one type per file" violation when you notice it, even outside the task, and report it.

## Style

- Declarations (methods, constructors, primary constructors, records, interfaces) with two or more parameters have one
  parameter per line, starting on the line after `(`, with `)` after the last one. Calls and lambdas are not affected.

```csharp
public Task<Ride?> FindByIdAsync(
    Guid id,
    CancellationToken cancellationToken)
```

- A dependency or infrastructure object is named after its type, without the `I`: `IVehicleRepository vehicleRepository`,
  never `vehicles`; `FleetDbContext fleetDbContext`; `IFleetClient fleetClient`. This covers parameters, fields,
  properties and locals. A collection uses the plural of the type (`IEnumerable<ISetupStep> setupSteps`). Names fixed by
  the framework stay (`builder`, `services`, `request`, `next`, `cancellationToken`, `DbContextOptions<T> options`), as
  do the usual names of short-lived platform objects (`connection`, `connectionString`, `command`, `channel`,
  `response`).
- An `if` with a one-line condition and a single one-line statement has no braces, and the statement goes on the next
  line. Keep the braces when the condition or the body takes more than one line, or when there is an `else`.

```csharp
if (!Enum.IsDefined(category))
    throw new ArgumentOutOfRangeException(nameof(category), category, "Unknown category.");
```

- In a multi-line condition, `&&` and `||` end the line; no line starts with them.
- No `ConfigureAwait(false)`: the code runs in ASP.NET Core and generic hosts, which have no `SynchronizationContext`.
- Comments, including XML documentation, are in English.
- XML documentation is optional, but when present it covers every parameter and type parameter.

## Test names

Test methods are named `Method_WhenScenario_ShouldResult`, each part in PascalCase.

- `Method` is the member under test (`Resolve`, `SaveChangesAsync`). In endpoint tests it is the use case
  (`CreateVehicle`, `StartRide`).
- Leave `WhenScenario` out when there is no particular scenario: `RunAsync_ShouldDeclareExchangesThenQueuesThenBindings`.
- The result starts with `Should` and names the outcome, not the status code number: `ShouldReturnNotFound`.

```csharp
public async Task StartRide_WhenTheVehicleIsLocked_ShouldReturnConflict()
```

## Structural changes

Ask the maintainer before creating a folder, project or package, or moving a type between layers, unless the approved
plan of the task already includes it.
