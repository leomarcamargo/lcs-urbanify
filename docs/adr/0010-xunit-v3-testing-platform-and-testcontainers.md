# 10. Adopt xUnit v3, Microsoft Testing Platform and Testcontainers

## Status

Accepted (December 2026)

## Context

Urbanify had no tests. Much of the behavior the project cares about depends on the real database and Redis: constraints,
concurrency tokens and locks. In-memory substitutes accept data that SQL Server rejects, and a shared test environment
makes results depend on what ran before. The assertion library must satisfy ADR 0004.

## Decision

We will write tests with xUnit v3 running on Microsoft Testing Platform, assert with Shouldly and write fakes by hand.
Tests that need infrastructure start their own containers with Testcontainers, using the same image tags as the
platform. Each service and the shared libraries have their own test project, and API tests host the service in process.

## Consequences

Tests that depend on the behavior of the database or Redis run against the real engines, with the same commands locally
and in CI; logic that does not depend on it may still use an in-memory provider. Running the suite needs Docker and
takes longer than in-memory tests alone. The image tags are repeated in the test fixtures and have to be updated
together with the AppHost. Hand-written fakes are more code than a mocking library, and show plainly what a test
assumes.
