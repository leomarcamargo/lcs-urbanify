# 7. Run Keycloak from a project image with a versioned realm and a public issuer

## Status

Accepted (December 2026)

## Context

A local identity provider usually fails in two ways. The realm is configured by hand in the console and every machine
ends up different, or the token issuer differs between the address a browser uses and the address a container uses, so
validation rejects valid tokens. Importing a realm through a mounted file also behaves differently across operating
systems and between Aspire and Compose.

Keycloak is Apache-2.0, which satisfies ADR 0004.

## Decision

We will build a project image from the official Keycloak image with the realm file copied into it, start it with
`--import-realm` and give it no data volume. We will fix the public issuer with `KC_HOSTNAME=http://localhost:18080`
and set `KC_HOSTNAME_BACKCHANNEL_DYNAMIC=true`, so services inside the container network can still reach Keycloak by
its internal address. Aspire and Compose build the same image (ADR 0006).

## Consequences

Every start gives the same realm, with no manual step. Changes made in the console are lost on restart, so the realm
file is the only place to change it, and a change rebuilds the image. The realm contains development passwords and a
client secret, which is acceptable only because it never leaves a developer machine. Local traffic is plain HTTP.
