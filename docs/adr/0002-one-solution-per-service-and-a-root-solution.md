# 2. Use one solution per service plus a complete root solution

## Status

Accepted (December 2026)

## Context

With the services in one repository (ADR 0001), a single solution loads every project even for a change in one
service, and it keeps growing with each new service. Solutions per service alone leave no place to build, test and
format everything at once, so a change in a shared library could break a service that nobody opened.

## Decision

We will keep one `.slnx` file per service and for the shared libraries, and `Rotamo.slnx` at the root with every
project. A service solution holds the service, the shared libraries it references and the platform projects needed to
run it. The shared libraries are consumed by project reference, not as packages.

## Consequences

Daily work opens only what it needs, and CI can build one service in isolation while the root solution still proves
that everything fits together. A new project has to be added to more than one solution, and a missing entry shows up
only when that solution is built or opened.
