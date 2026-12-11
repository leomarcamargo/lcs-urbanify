# 4. Accept only permissive open source libraries, with documented infrastructure exceptions

## Status

Accepted (December 2026)

## Context

Several libraries that are common in .NET moved to commercial licenses, among them MediatR 13, AutoMapper 15,
MassTransit 9, FluentAssertions 8 and Duende IdentityServer. A public repository that anyone may reuse should not carry
dependencies that cost money or restrict that reuse, and a transitive dependency can bring one in unnoticed.

Some pieces of the local platform have no practical permissive equivalent for what the project wants to show: SQL
Server is proprietary and free only for development and testing, Redis 8 is offered under RSALv2, SSPLv1 or AGPLv3, and
`Microsoft.Data.SqlClient` brings proprietary native libraries.

## Decision

We will accept only libraries under MIT, Apache-2.0, BSD-2-Clause, BSD-3-Clause, PostgreSQL or MPL-2.0, and check every
package, transitive ones included, with `nuget-license` on each pull request.

We will accept these exceptions: SQL Server Developer and Redis 8, run unmodified as local containers, and the two
proprietary native libraries of `Microsoft.Data.SqlClient`, listed by name and version in the license overrides.

## Consequences

A license problem fails the pull request instead of being found later. Some conveniences have to be written by hand,
such as object mapping. A package that declares its license as a file needs a manual entry, and each update of such a
package means reading its license again. The platform as configured is not meant for production use, because of the
SQL Server Developer edition.
