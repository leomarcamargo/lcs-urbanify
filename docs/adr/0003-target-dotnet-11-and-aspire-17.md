# 3. Target .NET 11 and Aspire 17

## Status

Accepted (December 2026)

## Context

Urbanify ran on .NET 9 with Aspire 9.3. The current long term support release of .NET is 10; .NET 11 is a standard term
support release with a shorter support window. The project has no production users, and one of its goals is to work
with the current platform.

## Decision

We will target .NET 11 in every project, pin the SDK in `global.json` and use Aspire 17. Package versions live only in
`Directory.Packages.props`.

## Consequences

The code uses the current language, runtime and Aspire features. The project has to move to the next release sooner
than it would on a long term support version, and some libraries are still built against the previous major version,
which has to be checked when they are updated.
