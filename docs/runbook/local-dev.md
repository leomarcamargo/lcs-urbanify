# Local development

> Minimal version created with the identity and secrets images (#4). Story #12 expands it with prerequisites,
> profiles and the Compose workflow.

## Run

Docker must be running.

```powershell
dotnet run --project src/Platform/Rotamo.AppHost
```

| Resource | Address |
|---|---|
| Fleet API | <http://localhost:5102> |
| Rides API | <http://localhost:5103> |

### Run profiles

A profile starts one service with the services it calls and the infrastructure they need. Without `--profile`,
everything starts.

| Profile | Services | Infrastructure besides SQL Server, RabbitMQ and `Rotamo.Setup` |
|---|---|---|
| `all` (default) | Fleet, Rides | Redis, Azurite, Mailpit, Keycloak, OpenBao |
| `fleet` | Fleet | Redis, Azurite, Keycloak, OpenBao |
| `rides` | Fleet, Rides | Redis, Keycloak, OpenBao |

```powershell
aspire run -- --profile rides
```

```powershell
dotnet run --project src/Platform/Rotamo.AppHost --launch-profile rides
```

The same names are launch profiles of the AppHost, so an IDE can start one of them. The Fleet and Rides solutions
include the AppHost, and their `.slnLaunch` file lets Visual Studio start it with the profile of the service.

### Debugging from a service solution

F5 in Visual Studio 2026 on `Rotamo.Rides.slnx`, with the AppHost running the `rides` profile, attaches the debugger to
Rides.API: breakpoints are hit without attaching by hand.

Visual Studio only starts projects that are loaded in the open solution. A service solution therefore also holds
`Rotamo.Setup` and, in its `dependencies` folder, the projects of other services that the AppHost or `Rotamo.Setup`
needs. Without them, the resource fails to start with `Don't know how to launch project`. A story that makes a service
call another one adds that service's projects to the caller's solution. `aspire run` has no such requirement.

Persistent containers started by another profile keep running in Docker. The dashboard shows what the current profile
uses.

The dependency map is in `src/Platform/Rotamo.AppHost/Profiles/RunProfiles.cs`. A story that makes a service use a new
resource or call another service updates it there.

The tests start their own containers, so they also need Docker:

```powershell
dotnet test --solution Rotamo.slnx
```

## Docker Compose

`deploy/compose/docker-compose.yaml` runs the `all` profile entirely in containers. It is generated from the AppHost:
never edit it by hand. After a change in the AppHost, regenerate it and commit the result:

```powershell
dotnet tool restore
```

```powershell
dotnet aspire publish -o deploy/compose
```

The tool manifest (`.config/dotnet-tools.json`) pins the Aspire CLI version that CI uses to check this file.

The addresses are the same as with `aspire run`, so stop one before starting the other, including the persistent
containers that `aspire run` leaves running. The Aspire dashboard is at <http://localhost:18888>, and its login link
is in `docker compose logs compose-dashboard`.

To run it, build the service images with the .NET SDK, then copy the development values over `.env` (`aspire publish`
writes that file with empty values):

```powershell
dotnet publish src/Platform/Rotamo.Setup -c Release /t:PublishContainer -p:LocalRegistry=Docker
```

```powershell
dotnet publish src/Services/Fleet/src/Rotamo.Fleet.API -c Release /t:PublishContainer -p:LocalRegistry=Docker
```

```powershell
dotnet publish src/Services/Rides/src/Rotamo.Rides.API -c Release /t:PublishContainer -p:LocalRegistry=Docker
```

```powershell
Copy-Item deploy/compose/.env.example deploy/compose/.env
```

```powershell
docker compose -f deploy/compose/docker-compose.yaml up -d --build --wait
```

`LocalRegistry=Docker` matters on a machine with more than one container runtime: the SDK may otherwise store the image
where Compose cannot see it. The images are not published to a registry yet, so running the Compose file still needs the .NET SDK.

`smoke.ps1` (or `smoke.sh`) does all of the above in a separate Compose project, checks a Keycloak token, the `/health`
of each service and the OpenBao seed, and removes what it started:

```powershell
./deploy/compose/smoke.ps1
```

A story that adds a service, a resource or a parameter adds its healthcheck and ports in the AppHost
(`PublishToCompose`), its image to both smoke scripts and its values to `.env.example`.

## Development credentials

Everything below is for local development only. None of it is a real secret, and none of it works outside a
developer machine.

### AppHost parameters

The AppHost reads its secret parameters from user secrets (`Parameters:<name>`). The dashboard prompts for any value
that is missing. Suggested development values:

| Parameter | Suggested value |
|---|---|
| `keycloak-admin-user` | `admin` |
| `keycloak-admin-password` | `Admin#Dev1` |
| `openbao-root-token` | `rotamo-dev-root-token` |

```powershell
dotnet user-secrets set Parameters:keycloak-admin-user admin --project src/Platform/Rotamo.AppHost
dotnet user-secrets set Parameters:keycloak-admin-password 'Admin#Dev1' --project src/Platform/Rotamo.AppHost
dotnet user-secrets set Parameters:openbao-root-token rotamo-dev-root-token --project src/Platform/Rotamo.AppHost
```

### SQL Server logins

`Rotamo.Setup` runs on every start, creates one database (`<service>-db`) and one login (`<service>`) per service, and
then exits. The login passwords are the `sql-login-<service>-password` parameters. The AppHost generates them on the
first run and keeps them in its user secrets, so no manual step is needed.

### Keycloak realm `rotamo`

Admin console: <http://localhost:18080> (user and password from the parameters above, realm `master`).

| User | Password | Role |
|---|---|---|
| `rider@demo` | `Rider#Dev1` | `rider` |
| `operator@demo` | `Operator#Dev1` | `fleet-operator` |

| Client | Secret | Flow |
|---|---|---|
| `rotamo-test` | `rotamo-test-dev-secret` | client credentials |

Get a token with the test client:

```powershell
curl -X POST http://localhost:18080/realms/rotamo/protocol/openid-connect/token `
  -d grant_type=client_credentials -d client_id=rotamo-test -d client_secret=rotamo-test-dev-secret
```

The realm is imported from `infra/keycloak/realm-rotamo.json` on every start and Keycloak keeps no volume, so changes
made in the console are lost on restart. Edit the JSON file instead. Stage 2 replaces this minimal realm.

### OpenBao

UI and API: <http://localhost:8200>, logging in with the `openbao-root-token` value. The server runs in dev mode
(in-memory, unsealed) and `infra/openbao/seed.sh` runs on every start. It enables KV v2 at `secret/`, writes the
policy and AppRole `rotamo-sample`, and stores a fictitious secret:

```powershell
curl -H "X-Vault-Token: rotamo-dev-root-token" http://localhost:8200/v1/secret/data/rotamo/sample/example
```
