# 9. Run a subset of services with AppHost profiles and declare the broker topology up front

## Status

Accepted (December 2026)

## Context

Starting every service to work on one of them costs memory and time, and the cost grows with each service. A second
AppHost per service would duplicate the platform definition that ADR 0006 keeps in one place.

Running part of the system also affects messaging. If a queue is created by its consumer, an event published while that
consumer is not running has nowhere to go and is lost.

## Decision

We will give the AppHost run profiles, chosen with `--profile <name>`. A profile starts a service, the services it
calls and the infrastructure they need, from a dependency map kept in the AppHost. Without a profile everything starts.
The AppHost starts services by project path, with no project reference to them.

We will declare exchanges, queues and bindings in `Rotamo.Setup` (ADR 0008), from a catalog in `Rotamo.Contracts`, for
all consumers, including those that are not running.

## Consequences

Working on one service starts only what it uses, and events wait in the queues for consumers that are down. The
dependency map is maintained by hand: a new call or resource that is not added to it breaks only that profile. Visual
Studio starts only projects loaded in the open solution, so the service solutions (ADR 0002) also list the projects the
AppHost launches. Queues of consumers that rarely run accumulate messages. The catalog is empty until the services
publish events.
