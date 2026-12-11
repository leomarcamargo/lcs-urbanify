---
name: new-service
description: Add a new microservice to the repository - projects, solutions, tests, database, AppHost profile, Compose, CI workflow and README. Use when a story introduces a service that does not exist yet.
---

# New service

`src/Services/Rides` is the reference: copy its structure, references and registration style. Create everything with the
`dotnet` CLI, never by hand and never with `mkdir`. Ports, database names and responsibilities of the planned services
come from the story.

## 1. Projects

- `dotnet new sln -n Rotamo.<Service> --format slnx -o src/Services/<Service>`
- `dotnet new classlib` for `Domain`, `Application` and `Infrastructure.Data`, and `dotnet new web` for `API`, each as
  `src/Services/<Service>/Rotamo.<Service>.<Layer>`. A Worker only when the story needs one.
- `dotnet new console` for `tests/Services/<Service>/Rotamo.<Service>.Tests`, then match the Rides test project (xUnit v3, MTP).
- `dotnet add <project> reference` and `dotnet add <project> package` as in Rides.
- Remove template files and properties that `Directory.Build.props` already sets. Set `ContainerRepository` in the API.

## 2. Solutions

- Add every project to `Rotamo.slnx` and to the service solution with `dotnet sln <solution> add`.
- The service solution also holds the shared libraries it uses, AppHost, ServiceDefaults, Setup and the projects of
  other services that the AppHost or Setup needs. Without them Visual Studio cannot start those resources.
- Add `Rotamo.<Service>.slnLaunch`, which starts the AppHost with the service profile.

## 3. Platform

- AppHost: `AddDotnetProject` (no project reference) with `ServiceDatabase("<service>")`, `WaitForCompletion(setup)`,
  health check and `PublishToCompose`. Check that the service is in the list of SQL logins.
- `Profiles/RunProfiles.cs`: its dependencies and profile. `Properties/launchSettings.json`: the launch profile.
- Setup: reference its `Infrastructure.Data` and register `AddServiceMigration`.
- Design-time factory in `Infrastructure.Data/Factories/`, then the skill `add-migration`.

## 4. Compose and CI

- `dotnet aspire publish -o deploy/compose` and add the new values to `deploy/compose/.env.example`.
- Add the image and the `/health` check to `smoke.ps1` and `smoke.sh`.
- Create `.github/workflows/service-<service>.yml` from `service-rides.yml`. In `pr-validation.yml` add its filter, its
  job and that job to the `needs` of `pr-validation`.

## 5. Documentation

- `README.md` in the service folder (projects, endpoints, dependencies, database, run, tests).
- Update `docs/runbook/local-dev.md`, `AGENTS.md` (profiles) and the root README.

Finish with the skill `verify`.
