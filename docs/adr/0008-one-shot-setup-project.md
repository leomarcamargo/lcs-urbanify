# 8. Run setup tasks in a one-shot Setup project

## Status

Accepted (December 2026)

## Context

Urbanify applied EF Core migrations when each API started. With more than one instance, instances race to migrate; the
API needs permission to change the schema; and a failed migration shows up as a service that does not start. The
databases and logins of ADR 0005 also have to exist before any service connects, and creating them needs administrator
credentials that no service should hold.

## Decision

We will run these tasks in `Rotamo.Setup`, a program that starts, creates the databases and logins, applies the
migrations of the services in the active run, declares the broker topology and exits. Services wait for it to finish.
Every step can run again on an existing environment. APIs never migrate.

## Consequences

Only Setup holds the administrator connection, and a failure stops the start with a clear cause. Setup references the
data project of every service to apply its migrations, which is the one exception to the rule that a service's projects
are used only by that service. A new service has to be added to Setup. Tests that host an API apply the migrations
themselves.
