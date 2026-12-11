---
paths:
  - "Directory.Packages.props"
  - "**/*.csproj"
---

# Projects and packages

## Use the CLI

- Create projects with `dotnet new <template> -o <path>` and register them with `dotnet sln <solution> add <project>`.
- Add references and packages with `dotnet add <project> reference` and `dotnet add <project> package`.
- Never write a `.csproj` or solution file from scratch, and never create folders with `mkdir`.
- Then adapt the generated files: remove what `Directory.Build.props` already sets and template files such as
  `Class1.cs`.

## Versions

- Versions exist only in `Directory.Packages.props`; project files reference packages without a version.
- Check the latest stable version on NuGet before pinning one.

## Licenses

- Only the licenses in `.github/licenses/allowed-licenses.json` are accepted. CI checks them with `nuget-license`.
- Not allowed: MediatR 13 or later, AutoMapper 15 or later, MassTransit 9, FluentAssertions 8 or later, Duende.
- After adding or removing a package, run `pwsh -File .github/licenses/update-report.ps1`; CI fails on an outdated
  `docs/licenses.md`.

## References

- A service never references a project of another service. The only exception outside services is `Rotamo.Setup`,
  which references each `Infrastructure.Data` project to apply migrations.
- BuildingBlocks never reference a service. `Rotamo.Domain.Core` has no dependencies.
- Domain depends only on `Domain.Core`; Application on Domain; Infrastructure.Data and API sit on the outside.
- The AppHost starts services by path (`AddDotnetProject`), without a project reference.

## Adding a package

Ask the maintainer first, unless the approved plan of the task already names it.
