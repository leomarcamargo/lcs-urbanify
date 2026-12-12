# 13. Reserve the vehicle synchronously and keep the rest of the flow asynchronous

## Status

Accepted

## Context

Starting a ride needs a vehicle that no other ride holds, and the vehicle belongs to Fleet while the ride belongs to
Rides. Each service has its own database, so one transaction cannot cover both. If Rides stored the ride first and told
Fleet afterwards, two riders could be promised the same vehicle until the message arrived. If everything were
synchronous, a slow Fleet or a slow downstream service would hold the rider's request.

The one rule that must never break is that a vehicle is not shared. Billing, notifications and telemetry can follow later
without that risk.

The alternatives considered were:

- Fully asynchronous start through events. Rejected: the rider would get an answer before the vehicle was secured, and
  the single-vehicle rule would depend on message timing.
- A distributed transaction or two-phase commit between the two databases. Rejected: it couples the services and no
  component of the stack supports it.
- A synchronous reservation in Fleet, with compensation in Rides. Chosen.

## Decision

We will reserve the vehicle in Fleet with a synchronous HTTP call and keep everything after the ride starts
asynchronous.

- Rides calls `POST /api/v1/vehicles/{id}/reservations` with the ride id as `Idempotency-Key`, then confirms the
  reservation, and only then stores the ride. The call is never retried automatically, because a repeat is the caller's
  decision; repeating it with the same key is safe.
- If storing the ride fails, or anything after the reservation does, Rides releases the vehicle. The release does not
  observe the token of the request, has its own short timeout and never throws: a failed release is logged.
- An unconfirmed reservation expires, and a Fleet job releases the expired ones, so a crashed or partitioned Rides does
  not hold a vehicle for ever.
- Finish and cancel release the vehicle after the ride is saved. The ride is the source of truth: a failed release does
  not undo it.

## Consequences

The vehicle cannot be promised twice, and the rider gets an answer that already reflects it. A start depends on Fleet
being up, and a Fleet outage refuses new rides while rides in progress are not affected.

A confirmed reservation has no expiry. A release that fails after the confirmation, or a crash between the
confirmation and the storing of the ride, leaves the vehicle in a ride in Fleet until it is released again. This has to
be closed by a reconciliation job or by events, and it is watched through the warning log of the failed release.

Compensation is best effort and the database of Rides remains the guarantee of the single active ride
([ADR 0012](0012-single-active-ride-with-database-constraints-and-redis-lock.md)).
