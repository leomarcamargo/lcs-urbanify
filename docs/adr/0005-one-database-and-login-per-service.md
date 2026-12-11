# 5. Keep one SQL Server database and login per service

## Status

Accepted (December 2026)

## Context

Independent services (ADR 0001) lose their independence when they share tables: a schema change in one breaks another,
and nothing stops a query from joining across the boundary. One database server per service would isolate them fully
but is too heavy for a developer machine. Schemas in a shared database separate names, but one connection string still
reaches everything unless permissions are managed carefully.

## Decision

We will run one SQL Server instance locally, with one database named `<service>-db` and one login named `<service>` per
service. A login is a user only of its own database, where it is the owner. A service receives only its own connection
string.

SQL Server, already used by Urbanify, stays as the database under the exception of ADR 0004.

## Consequences

A service cannot read another service's data, even by mistake, so data that two services need has to travel through an
API or an event. The services still share the instance, so its capacity and availability are common to all of them.
Because each login owns its database, a service account has more permissions than it needs at run time.
