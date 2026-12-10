# Contributing to Rotamo

This document describes how work flows from an issue to `main`. Everything that goes to GitHub (issues, branches, commits, pull requests, code and ADRs) is written in English.

## Backlog

- **Releases** are GitHub milestones named `v<major>.<minor> · <Name>` (for example `v0.1 · Foundation`). A closed release is never reopened; later work goes to the next release.
- **Epics** (`type:epic`) group a feature. **Stories** (`type:story`) are sub-issues of an epic and are the unit of delivery.
- **One story = one branch = one pull request.**

## Branches

Pattern: `<type>/<issue>-<short-slug>`, lowercase kebab-case, created from `main`.

| Example | Meaning |
|---|---|
| `build/2-repo-skeleton` | Build setup for issue #2 |
| `feat/15-vehicle-reservations` | Feature for issue #15 |
| `test/19-concurrency-tests` | Tests for issue #19 |

The `<type>` is one of the commit types below.

## Commits

Commits follow [Conventional Commits](https://www.conventionalcommits.org/):

```
<type>(<scope>): <summary> (#<issue>)

<body: why the change was made>
```

- The summary is imperative, lowercase, has no trailing period, and the whole first line is at most 72 characters.
- The body explains **why**, not what (the diff shows what).
- A breaking change adds `!` after the scope (`feat(rides)!: ...`) and a `BREAKING CHANGE:` footer.

Example: `feat(fleet): add idempotent vehicle reservations (#15)`

### Types

| Type | Use for |
|---|---|
| `feat` | A new capability |
| `fix` | A bug fix |
| `refactor` | A code change that neither fixes a bug nor adds a capability |
| `perf` | A performance improvement |
| `test` | Adding or fixing tests |
| `docs` | Documentation only |
| `build` | Build system, SDK, packages, repository layout |
| `ci` | CI workflows |
| `chore` | Maintenance that fits no other type |

### Scopes

The scope is the area of the change, in kebab-case:

`platform`, `building-blocks`, `fleet`, `rides`, `accounts`, `billing`, `payments`, `notifications`, `gateway`, `backoffice`, `messaging`, `integrations`, `simulator`, `ci`, `ai`, `docs`.

## Code organization

These rules apply to every C# project, except `Rotamo.AppHost` and `Rotamo.ServiceDefaults`, which are standard Aspire projects that are not expected to grow.

- **One type per file**, named after the type. This includes small helpers and test fakes; do not nest them.
- **Nothing loose in the project root** besides the entry point (`Program.cs`) and the project file.
- **Folders by role, always in the plural**: interfaces in `Abstractions/`, option classes in `Options/`, extension methods in `Extensions/`, enums in `Enums/`, and one folder per responsibility for the rest (`Databases/`, `Brokers/`, `Interceptors/`, ...).
- **`Rotamo.Infrastructure.Core` is the exception: folders by context** (`Correlations/`, `Storages/`). The contract, implementation and enums of one subject stay together.
- **Namespaces follow folders.**
- **Test projects mirror the folders** of the code they test, with fakes in `Fakes/`.

## Pull requests

- One pull request per story, opened from the story branch to `main`.
- The **title follows the commit format**, because it becomes the commit message on `main`. The `pr-validation` workflow rejects titles that do not match.
- The body contains `Closes #<issue>` and the definition-of-done checklist from the [pull request template](.github/pull_request_template.md).
- The `pr-validation` check (restore, build, tests, formatting and title) must pass before merging.

## Merging

Pull requests are merged with **squash merge**, so `main` has exactly one commit per story, with the pull request title as its message. Force pushes to `main` are not allowed.

## Local checks

Run the same checks as the `pr-validation` workflow before opening a pull request:

```shell
dotnet restore Rotamo.slnx
dotnet build Rotamo.slnx --no-restore
dotnet test --solution Rotamo.slnx --no-build
dotnet format Rotamo.slnx --verify-no-changes
```

Warnings are treated as errors (`Directory.Build.props`), and package versions are managed centrally in `Directory.Packages.props`: project files reference packages without a version.
