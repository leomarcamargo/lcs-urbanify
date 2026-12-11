# 6. Use Aspire as the single source of truth and generate the Compose file

## Status

Accepted (December 2026)

## Context

The platform has to run for someone who develops it, with debugging and a dashboard, and for someone who only wants to
see it working, with plain containers. Aspire covers the first case and Docker Compose the second. Two definitions
written by hand drift apart: a port, a variable or a dependency is changed in one and forgotten in the other.

## Decision

We will describe the platform only in the Aspire AppHost and generate `deploy/compose/docker-compose.yaml` from it with
`aspire publish`. What Compose needs and the model does not say, such as health checks, host ports and image builds, is
set in the AppHost. The generated file is committed and never edited by hand, and both modes use the same host ports.

## Consequences

There is one place to change the platform, and CI fails when the committed Compose file differs from a regenerated one
or does not pass a smoke test. The project depends on how well the Aspire Docker publisher covers each resource: a
resource it cannot publish, such as the Azure Storage emulator, needs its own declaration for publish mode. The two
modes cannot run at the same time because they share ports.
