# AI Agent Guidelines for Confirmit CATI Interviewer API

This document defines operational rules and conventions for AI agents working with this repository.

## Repository Overview

Confirmit CATI Interviewer API is the backend service for the CATI Interviewer web application. It manages the interviewer workflow: console state machine, telephony integration, interview delivery, appointment scheduling, transfer operations, chat, notifications, and dialer communication. It also contains the WorkflowEngine library that drives the interviewer console state machine.

The repository is maintained by the **CATI backend team**.

### Architecture

The repository contains two main projects:

#### Confirmit.CatiInterviewer.Api (Web API)
An ASP.NET Core Web API that exposes REST endpoints for the interviewer client:

- **Controllers/** — REST API endpoints for consoles, notifications, transfers, appointments, chats, dialer events, health checks
- **Services/** — Application services
- **DAL/** — Data access layer (SQL queries, stored procedures)
- **Authorization/** — Custom authorization policies and handlers
- **Providers/** — Data providers and factories
- **VoiceXml/** — VoiceXML generation for IVR telephony integration
- **Logging/** — Custom logging infrastructure

#### Confirmit.CatiInterviewer.WorkflowEngine (Library)
A state machine engine that drives the CATI interviewer console through its lifecycle:

- **Controllers/Workflows/** — Workflow controllers for each interviewer workflow stage (login, telephony setup, dial type config, IVR config, task selection, interview lookup, interview delivery, interviewing, logout)
- **Controllers/Operations/** — Fine-grained operation controllers within workflows
- **Commands/** — Command pattern implementation for state transitions
- **State/** — Console state management
- **Events/** — Domain events
- **Models/** — Workflow models and DTOs
- **Services/** — Workflow services (telephony, softphone, dialer drivers)

### Tech Stack

| Category | Technology |
|----------|-----------|
| Language | C# (.NET 10) |
| Framework | ASP.NET Core Web API |
| Database | Microsoft SQL Server |
| Message Broker | RabbitMQ |
| Authentication | OIDC / Introspection + JWT (Confirmit Identity) |
| Telephony | VoiceXML, Softphone, Dialer integration |
| Observability | OpenTelemetry, Serilog |
| Build System | Cake (build.cake) |
| CI/CD | TeamCity + Helm/Kubernetes |
| Container | Docker (ACR: confirmithorizonsdev) |

### Directory Structure

```
code/
  Confirmit.CatiInterviewer.Api.sln
  src/
    Confirmit.CatiInterviewer.Api/          # Main API project
      Controllers/                           # REST API endpoints
      Services/                              # Application services
      DAL/                                   # Data access layer
      Authorization/                         # Auth policies
      Providers/                             # Data providers
      VoiceXml/                              # IVR/VoiceXML generation
      Logging/                               # Custom logging
      Properties/                            # Launch settings
      appsettings.json                       # Base configuration
      appsettings.Development.json           # Local dev overrides
      appsettings.TelepresenceDevelopment.json  # Telepresence overrides
    Confirmit.CatiInterviewer.WorkflowEngine/  # Console state machine library
      Controllers/
        Workflows/                           # Workflow stage controllers
        Operations/                          # Operation controllers
      Commands/                              # Command pattern
      State/                                 # Console state management
      Events/                                # Domain events
      Models/                                # Workflow models
      Services/                              # Telephony, softphone, dialer
  test/
    Confirmit.CatiInterviewer.Api.xUnitTests/          # Unit tests
    Confirmit.CatiInterviewer.Api.xIntegrationTests/   # Integration tests
  tools/
    SurveysCleaner/                          # Utility tool for cleaning test surveys
Dockerfile
build.cake                                   # Cake build script
helm/                                        # Helm charts for K8s deployment
transform/                                   # Config transforms
```

### Relations with Other CATI Applications

- **[confirmit-catiinterviewer-client](https://gitlab.com/pgforsta/forsta/forsta-plus/horizons-applications/confirmit-catiinterviewer-client)** — Frontend web application that consumes this API. The client gateway proxies requests to this API.
- **[confirmit-catisupervisor-api](https://gitlab.com/pgforsta/forsta/forsta-plus/horizons-applications/confirmit-catisupervisor-api)** — Supervisor API; shares database and manages interviewer assignments, monitoring, and scheduling.
- **[confirmit-cati-agent](https://gitlab.com/pgforsta/forsta/forsta-plus/horizons-applications/confirmit-cati-agent)** — Background agent; processes async tasks for CATI operations.
- **[confirmit-cati-packages](https://gitlab.com/pgforsta/forsta/forsta-plus/horizons-npm/confirmit-cati-packages)** — Shared CATI UI component library (consumed by the client, not this API).
- **dictionary-api** — Service discovery; provides URLs for all cluster services. This API registers as `Confirmit.CatiInterviewer.Api` in the dictionary.
- **Legacy SOAP services** — Authoring WCF service accessed via Connected Services.

## Development Workflow

### Prerequisites

- .NET 10 SDK (or newer)
- Docker (e.g., Rancher Desktop) for containerized builds
- Cake .NET Tool (`dotnet tool install --global Cake.Tool`)
- GitVersion .NET Tool (`dotnet tool install --global GitVersion.Tool`)

### Building

```bash
# Restore and build
dotnet build code/Confirmit.CatiInterviewer.Api.sln

# Or via Cake
dotnet cake build.cake
```

### Running Locally

The API runs on `http://localhost:5000` by default (see `Properties/launchSettings.json`).

#### Without Telepresence (standalone)
```bash
cd code/src/Confirmit.CatiInterviewer.Api
dotnet run
# Swagger UI: http://localhost:5000/swagger
```

#### With Telepresence
1. Connect to a dev cluster (see Telepresence Setup below)
2. Ensure all `Confirmit__*` environment variables are exported in the current shell (telepresence intercept populates these automatically)
3. Set the additional required env var (see [Telepresence Limitation](#telepresence-limitation--confirmitconfiguration-workaround) below):
   ```bash
   export Confirmit__Site__Config__RestApiURL="http://dictionary-api.horizons/"
   ```
4. Run the API:
```bash
cd code/src/Confirmit.CatiInterviewer.Api
ASPNETCORE_ENVIRONMENT=TelepresenceDevelopment dotnet run
# Swagger UI: http://localhost:5000/swagger
```

The `appsettings.TelepresenceDevelopment.json` provides cluster-specific overrides (service URL suffixes, proxy suffixes, JWT configuration, SOAP endpoints).

### Telepresence Setup

Use Telepresence when you need to run the API locally against the remote K8s cluster (database, RabbitMQ, identity provider, other APIs).

For tool installation and setup, follow the [`dev-env/AGENTS.md`](https://gitlab.com/pgforsta/forsta/forsta-plus/kubernetes/dev-env/-/blob/master/AGENTS.md) guide:
- **Linux/Devin**: See the "AI Agent / Linux Setup" section
- **Windows**: Use `set-dev horizons-dev1` (PowerShell) after Azure login
- **Mac**: Use `set-dev-mac horizons-dev1` after Azure login

To disconnect: `telepresence quit -s`

#### Multi-Application Development

When running this API alongside other local services:
1. Run a local dictionary-api with overrides pointing to your local API instance
2. Set `Confirmit__Urls__ApiDictionary=http://localhost:5000/namespaced` for other apps
3. Add override in dictionary-api's `appsettings.Development.json`:
   ```json
   { "Confirmit": { "ApiDictionary": { "Overrides": { "Confirmit.CatiInterviewer.Api": "http://localhost:5101" } } } }
   ```
4. Update `launchSettings.json` applicationUrl to match the override port (e.g., `http://localhost:5101`)

See [How to do development with Telepresence](https://pressganey.atlassian.net/wiki/spaces/FEH/pages/1576685296) and [Set up CATI repositories to work on laptop](https://pressganey.atlassian.net/wiki/spaces/CATI/pages/1536588974) for full details.

### When Telepresence Is Needed

**NOT needed** for: code changes, refactoring, linting, unit tests (`dotnet test` on xUnitTests project), builds, MR management, code review, documentation updates.

**Needed** for: running the API locally (`dotnet run`), integration tests (`dotnet test` on xIntegrationTests project), debugging runtime/integration issues, verifying API or workflow behavior against real cluster services.

**Decision rule**: Skip telepresence for code-only tasks. Include it only when running the API or integration tests.

### Devin Usage

Devin runs on a Linux VM. Two approaches for telepresence:

- **Session-only**: Each session installs tools following `dev-env/AGENTS.md` and connects. Takes 2-3 extra minutes.
- **Machine setup (recommended)**: Pre-install tools via Devin Machine Configuration mode. Each session only needs `az login` + `set-dev-mac`.

For tasks that don't need telepresence (most code changes), skip the telepresence setup entirely to save time and ACUs.

### Running Tests

- **Unit tests**: `dotnet test code/test/Confirmit.CatiInterviewer.Api.xUnitTests/`
- **Integration tests** (requires telepresence): `dotnet test code/test/Confirmit.CatiInterviewer.Api.xIntegrationTests/`

**Running integration tests with telepresence**: Integration tests resolve the service URI via `GetServiceUri()` in the test fixture, which checks environment variables in order: `Confirmit__Development__Host` → `Confirmit__Deployment__Hostname` → fallback. When telepresence env vars are sourced from `~/.confirmit-env`, `Confirmit__Deployment__Hostname=localhost:5000` is already set, so tests automatically connect to the locally-running API on port 5000.

**Note on port**: The `launchSettings.json` overrides `ASPNETCORE_URLS` to `http://localhost:5000`, so the API always binds to port 5000 regardless of any env var override.

To run integration tests:
1. Start the API locally with telepresence (see [With Telepresence](#with-telepresence) above)
2. In a separate terminal, source the same env vars and run tests:
   ```bash
   source ~/.confirmit-env
   export Confirmit__Site__Config__RestApiURL="http://dictionary-api.horizons/"
   dotnet test code/test/Confirmit.CatiInterviewer.Api.xIntegrationTests/ --filter "FullyQualifiedName~HealthzTests|FullyQualifiedName~SwaggerTests"
   ```
3. Lightweight tests (HealthzTests, SwaggerTests, TimeZonesTests) pass quickly. Heavier tests (ConsolesTests, TelephonyTests) require full test data setup and may take longer.

## Agent Emails

Use the following author emails when committing as an AI agent:

| Agent | Git author email |
| ----- | ---------------- |
| Devin | devin.ai@pressganey.com |

## Git Workflow

### Branch Naming

Branch names must be prefixed with the Jira ticket ID:
- Format: `CATI-{id}-descriptive-name`
- Example: `CATI-5700-add-agents-md`

### Commit Messages

- Use simple, descriptive commit messages with the Jira ID prefix
- Always append a `Co-authored-by` trailer for the MR assignee:

```
CATI-5700: Add AGENTS.md with AI agent guidelines

Co-authored-by: Name <email@pressganey.com>
```

### Commit Author Email

```bash
git -c user.email="devin.ai@pressganey.com" commit -m "Your message"
```

### Merge Requests

- Create MRs as **Draft** initially
- MR title should contain generic information about the task
- Set the user who requested the task as the **Assignee**
- Check the **"Delete source branch when merge request is accepted"** checkbox
- Keep the default MR template in `.gitlab/merge_request_templates/default.md`; respect and preserve the reviewers specified in the template

### Addressing MR Comments

When addressing comments in an MR, reply **directly on the comment thread** explaining:
- What was the intention or why this is an error
- What is the decision (solution or why it should remain as-is)

## Verification Checklist

Run this checklist **before** moving an MR out of Draft:

1. `dotnet build code/Confirmit.CatiInterviewer.Api.sln` compiles without errors
2. `dotnet test code/test/Confirmit.CatiInterviewer.Api.xUnitTests/` passes
3. Integration tests pass (if telepresence is available)

## Notes

### Template-based Repository

This repository is built from the Confirmit MicroService template. Infrastructure files (Dockerfile, build.cake, Helm charts, OctopusDeploy configs) follow template conventions. Do not modify template files without a strong reason.

### Configuration Environments

- `appsettings.json` — Base configuration with Octopus placeholders
- `appsettings.Development.json` — Local development (no cluster access needed)
- `appsettings.TelepresenceDevelopment.json` — Telepresence development with cluster service URL overrides, proxy suffixes, and JWT configuration

Use `ASPNETCORE_ENVIRONMENT=TelepresenceDevelopment` when running with telepresence.

### WorkflowEngine State Machine

The WorkflowEngine is a critical component that drives the interviewer console through workflow stages. Changes to workflow controllers or state transitions should be tested carefully as they affect the core interviewing experience. The workflow follows a sequence: Login -> Configure Telephony -> Configure Dial Type -> (optional IVR) -> Task Selection -> Interview Lookup -> Interview Delivery -> Interviewing -> Logout.

### RabbitMQ and Cache Invalidation

When modifying code that changes specific database tables (BvBackendInstance, BvDialers, BvBreakType, BvCallCenter, etc.), ensure a RabbitMQ message is published via `SqlTableUpdatedMessagePublisher` to clear in-memory cache in the backend. See the MR checklist for the full list of affected tables.

### Telepresence Limitation — Confirmit.Configuration Workaround

All CATI API apps use the legacy `Confirmit.Configuration` NuGet package (v27.0.25), which loads configuration from SQL Server during startup. When running locally with telepresence, the library's internal `GetStringValue()` method calls `CheckLastChanged()` → `ForceConfigurationRefresh()` → `LoadSettingsFromSql()`, which attempts a SQL connection. This connection can fail due to TLS/encryption incompatibilities between the `Microsoft.Data.SqlClient` version bundled in the app and the cluster SQL Server.

The `GetStringValue()` method checks for an environment variable override **before** calling `CheckLastChanged()`. By setting `Confirmit__Site__Config__RestApiURL`, the first SQL-triggering code path (`DictionaryApiUrl` → `RestApiUrl` → `GetStringValue("RestApiURL")`) is bypassed. Once past the initial startup, the library successfully loads full configuration from SQL via the container crypto path.

**Required extra environment variable** (in addition to the standard telepresence env vars):
```bash
export Confirmit__Site__Config__RestApiURL="http://dictionary-api.horizons/"
```

**Critical**: The `Confirmit__ContainerEnvironment=true` env var must be present (set automatically by telepresence intercept). Without it, the library falls back to `RSACryptComp` which uses Windows CAPI and fails on Linux with `PlatformNotSupportedException`.

**Verified working env vars** (all set by telepresence intercept except `Confirmit__Site__Config__RestApiURL`):
- `Confirmit__ContainerEnvironment=true`
- `Confirmit__ContainerCryptoKey=<from cluster>`
- `Confirmit__SurveyC=<encrypted, from cluster>`
- `Confirmit__SQLServerName=horizons-system-mssql.horizons`
- `Confirmit__Urls__ApiDictionary=http://dictionary-api.horizons/namespaced`
- `Confirmit__DatabasePrefix=dev1_`
- `Confirmit__Site__Config__RestApiURL=http://dictionary-api.horizons/` ← **add this manually**

### Activity Logging

The API includes an activity logging system that records interviewer actions. When adding new endpoints or modifying existing ones, consider whether activity events should be added or updated (see MR checklist).
