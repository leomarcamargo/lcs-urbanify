# 14. Use CQRS with Mediator, validate commands with FluentValidation and map by hand

## Status

Accepted

## Context

Each use case of a service should be one small, testable unit, reached from the endpoint through a single entry point.
Input validation should not be repeated in every handler, and the mapping between entities and the DTOs of the API
should be easy to follow.

MediatR and AutoMapper, the usual choices, have moved to commercial licenses, which the rule of using only permissive
open source libraries ([ADR 0004](0004-permissive-open-source-libraries-only.md)) does not allow.

## Decision

We will separate commands and queries with the open source Mediator library, validate with FluentValidation and map by
hand.

- Each use case is a request and a handler in `Commands/<UseCase>` or `Queries/<UseCase>`. Endpoints only build the
  request and send it through `IMediator`.
- Validators sit beside the request they check. A pipeline behavior runs them before the handler, and a failure becomes
  a 400 ProblemDetails with the errors by field.
- Entities are mapped to DTOs by extension methods in `Mappings`. No mapping library is used.
- Handlers are registered as scoped, because they depend on the database context.

## Consequences

Endpoints stay thin and every use case can be tested without HTTP. Validation lives in one place and cannot be
forgotten in a handler.

Manual mapping means more code and a test or a compile error when a property is added, which is preferred to the hidden
behavior of a mapper. The pipeline adds one step to every request, which is negligible next to the database call.
