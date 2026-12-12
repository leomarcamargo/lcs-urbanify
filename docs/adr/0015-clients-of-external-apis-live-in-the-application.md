# 15. Keep the client of each external API in a Clients folder of the Application, behind an interface

## Status

Accepted

## Context

A service calls other services and external providers. The call has two parts: what the service needs (reserve a
vehicle, read a telemetry reading) and how it is done (HTTP routes, headers, the JSON of the other side). Rides kept the
contract in the Application project and the HTTP client in the API project, so the API held code that is not an
endpoint.

The usual answer is ports and adapters: the Application defines the contract and an infrastructure project implements
it. With one project per external API, plus a Core project for the contracts so that the adapter cannot see the
handlers, every service that calls another would add two to three projects. The Bemine Split API instead keeps its
services in the Application and only separates the providers that have several implementations. The repository
already plans about 40 projects.

The isolation that extra projects give is small here: a client class used by mistake by a handler. A test can catch that,
and the Fleet JSON is a versioned contract (`/api/v1`) that does not change shape without a new version.

The alternatives considered were:

- A Core project and one infrastructure project per external API. The compiler stops the client from reaching the
  handlers, at the cost of two projects for the first API of every service.
- A contract and a client in one infrastructure project referenced by the Application. The Application then depends on
  infrastructure and on its types.
- A generated client, for example with Refit. Rejected for now: the Fleet client translates statuses into domain
  exceptions, which a generated client does not do, so a hand-written layer would remain on top of it.
- The client and its contract in the Application. Chosen.

## Decision

We will keep the client of each external API in `Clients/<Api>/` of the Application project of the service that calls it.

- The folder holds the interface (`IFleetClient`), the implementation (`FleetClient`) and the request and response
  models (`Models/`) of that API. The models are the types that read and write the JSON of the other side.
- Handlers and services depend on the interface only. A test fails if a constructor in the Application takes a client
  class instead of its interface.
- The client translates what the other side answers into the exceptions of the domain (not found, conflict). Callers
  never see HTTP statuses.
- The API project registers the typed `HttpClient` in `Program.cs` and holds no client code.
- A service never references the client of another service. Generic technical contracts that several services use,
  such as storage or correlation, stay in `Rotamo.Infrastructure.Core`.

## Consequences

Everything about one external API is in one folder, and a new API is one more folder with no new project, package or
reference. The Application depends on `HttpClient` from the base library and on nothing else.

The compiler does not stop a handler from using the client class; the architecture test does. If the Application grows
several clients that need their own dependencies, or a worker needs a client without the rest of the Application,
splitting the folder into its own project is a small move.
