# 1. Organize the system as independent microservices in a monorepo

## Status

Accepted (December 2026)

## Context

Rotamo grew out of Urbanify, which had two APIs, Rides and Vehicles, with no clear boundary between them. The business
is deliberately simple: the project exists to show architecture, integrations and reliability across several services.

A modular monolith would be cheaper to run and would hide most of the problems the project wants to deal with, such as
calls that fail, messages that arrive twice and data that is only eventually consistent. One repository per service
would match how separate teams work, but with a single developer it would turn every cross-service change into several
pull requests and require publishing the shared libraries as packages.

## Decision

We will build independent services in one repository, each under `src/Services/<Service>/` with its own source and
README, and its tests under `tests/Services/<Service>/`, so that `src/` holds only production code. A service never
references a project of another service: services talk only through APIs or events. Code that more than one service
needs lives in `src/BuildingBlocks/`, which holds technical code only, never business rules.

## Consequences

A change that spans services is one pull request, checked by one pipeline. The boundaries are not enforced by separate
repositories, so they rely on project references being reviewed. A shared library change rebuilds every service that
uses it. Running the whole system takes more memory and containers than a monolith would.
