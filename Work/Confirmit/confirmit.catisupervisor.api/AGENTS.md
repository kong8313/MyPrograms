# AI Agent Guidelines for Confirmit CATI Supervisor API

This document defines operational rules and conventions for AI agents working with this repository.

## Repository Overview

Confirmit CATI Supervisor API is the backend service for the CATI Supervisor web application. It provides REST API endpoints for managing telephone interviewing operations: call centers, interviewers, surveys, scheduling, call management, monitoring, quotas, reporting, and supervisor-to-interviewer communication.

The repository is maintained by the **CATI backend team**.

### Architecture

The service is a .NET ASP.NET Core Web API application following a layered architecture:

- **Controllers/** — REST API endpoints organized by feature domain
- **Domain/** — Business logic layer
  - **Services/** — Service classes implementing business operations (call management, monitoring, scheduling, hub synchronization, IVR configuration, etc.)
  - **Models/** — Domain models and DTOs
  - **DataAccess/** — Data access layer (SQL queries, API clients)
  - **Encryption/** — Encryption utilities
- **Infrastructure/** — Cross-cutting infrastructure concerns
- **Common/** — Shared utilities and helpers
- **Connected Services/** — External SOAP service references (legacy Authoring/Management/Multimode WCF services)

### Key API Domains

| Controller Group | Purpose |
|-----------------|---------|
| `Surveys/` | Survey management, assignments, quotas, respondents, interviews, dialer settings |
| `CallManagement/` | Call management operations, views, filters, sample status, shift types |
| `Interviewers/` | Interviewer management, live monitoring, audio monitoring |
| `Reports/` | Interviewer productivity, survey productivity, survey overview, concurrency reports |
| `Service/` | Internal trusted endpoints for inter-service communication |
| Root controllers | Call centers, groups, dialers, timezones, chat, notifications, scheduling scripts, transfers, health checks |

### Tech Stack

| Category | Technology |
|----------|-----------|
| Language | C# (.NET 10) |
| Framework | ASP.NET Core Web API |
| Database | Microsoft SQL Server |
| Message Broker | RabbitMQ |
| Authentication | OIDC / Introspection (Confirmit Identity) |
| Observability | OpenTelemetry, Serilog |
| Build System | Cake (build.cake) |
| CI/CD | TeamCity + Helm/Kubernetes |
| Container | Docker (ACR: confirmithorizonsdev) |

### Directory Structure

```
code/
  Confirmit.CatiSupervisor.Api.sln
  src/
    Confirmit.CatiSupervisor.Api/        # Main API project
      Controllers/                        # REST API endpoints
        CallManagement/                   # Call management feature
        Interviewers/                     # Interviewer monitoring
        Reports/                          # Reporting endpoints
        Resources/                        # Resource management
        Service/                          # Internal trusted endpoints
        Surveys/                          # Survey management
      Domain/
        DataAccess/                       # DB queries, API clients
        Models/                           # Domain models, DTOs
        Services/                         # Business logic
          Monitoring/                     # Live/audio monitoring
          Timezones/                      # Timezone management
          WebServices/                    # Legacy SOAP service wrappers
      Infrastructure/                     # Cross-cutting concerns
      Common/                             # Shared utilities
      Properties/                         # Launch settings
      appsettings.json                    # Base configuration
      appsettings.Development.json        # Local dev overrides
      appsettings.TelepresenceDevelopment.json  # Telepresence overrides
  test/
    Confirmit.CatiSupervisor.Api.xUnitTests/          # Unit tests
    Confirmit.CatiSupervisor.Api.xIntegrationTests/   # Integration tests
Dockerfile
build.cake                                # Cake build script
helm/                                     # Helm charts for K8s deployment
Helm/                                     # Additional Helm config
```

### Relations with Other CATI Applications

- **[confirmit-catisupervisor-client](https://gitlab.com/pgforsta/forsta/forsta-plus/horizons-applications/confirmit-catisupervisor-client)** — Frontend web application that consumes this API. The client gateway proxies requests to this API.
- **[confirmit-catiinterviewer-api](https://gitlab.com/pgforsta/forsta/forsta-plus/horizons-applications/confirmit-catiinterviewer-api)** — Interviewer API; shares database and some RabbitMQ messaging patterns.
- **[confirmit-cati-agent](https://gitlab.com/pgforsta/forsta/forsta-plus/horizons-applications/confirmit-cati-agent)** — Background agent that processes async tasks (synchronization, quota balancing, alerts) for CATI operations.
- **[confirmit-reviewer-client](https://gitlab.com/pgforsta/forsta/forsta-plus/horizons-applications/confirmit-reviewer-client)** — Reviewer client; integrates with supervisor workflows.
- **dictionary-api** — Service discovery; provides URLs for all cluster services. This API registers as `Confirmit.CatiSupervisor.Api` in the dictionary.
- **Legacy SOAP services** — Authoring, Management, and Multimode WCF services accessed via Connected Services.

## Development Workflow

### Prerequisites

- .NET 10 SDK (or newer)
- Docker (e.g., Rancher Desktop) for containerized builds
- Cake .NET Tool (`dotnet tool install --global Cake.Tool`)
- GitVersion .NET Tool (`dotnet tool install --global GitVersion.Tool`)

### Building

```bash
# Restore and build
dotnet build code/Confirmit.CatiSupervisor.Api.sln

# Or via Cake
dotnet cake build.cake
```

### Running Locally

The API runs on `http://localhost:5000` by default (see `Properties/launchSettings.json`).

#### Without Telepresence (standalone)
```bash
cd code/src/Confirmit.CatiSupervisor.Api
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
cd code/src/Confirmit.CatiSupervisor.Api
ASPNETCORE_ENVIRONMENT=TelepresenceDevelopment ASPNETCORE_URLS="http://localhost:5000" dotnet run
# Swagger UI: http://localhost:5000/swagger
```

The `appsettings.TelepresenceDevelopment.json` provides cluster-specific overrides (service URL suffixes, SOAP endpoints).

### Telepresence Setup

Use Telepresence when you need to run the API locally against the remote K8s cluster (database, RabbitMQ, other APIs).

For tool installation and setup, follow the [`dev-env/AGENTS.md`](https://gitlab.com/pgforsta/forsta/forsta-plus/kubernetes/dev-env/-/blob/master/AGENTS.md) guide:
- **Linux/Devin**: See the "AI Agent / Linux Setup" section
- **Windows**: Use `set-dev horizons-dev1` (PowerShell) after Azure login
- **Mac**: Use `set-dev-mac horizons-dev1` after Azure login

To disconnect: `telepresence quit -s`

#### Multi-Application Development

When running this API alongside other local services (e.g., dictionary-api, supervisor-client):
1. Run a local dictionary-api with overrides pointing to your local API instance
2. Set `Confirmit__Urls__ApiDictionary=http://localhost:5000/namespaced` for other apps
3. Add override in dictionary-api's `appsettings.Development.json`:
   ```json
   { "Confirmit": { "ApiDictionary": { "Overrides": { "Confirmit.CatiSupervisor.Api": "http://localhost:5100" } } } }
   ```
4. Update `launchSettings.json` to match the override port

See [How to do development with Telepresence](https://pressganey.atlassian.net/wiki/spaces/FEH/pages/1576685296) and [Set up CATI repositories to work on laptop](https://pressganey.atlassian.net/wiki/spaces/CATI/pages/1536588974) for full details.

### When Telepresence Is Needed

**NOT needed** for: code changes, refactoring, linting, unit tests (`dotnet test` on xUnitTests project), builds, MR management, code review, documentation updates.

**Needed** for: running the API locally (`dotnet run`), integration tests (`dotnet test` on xIntegrationTests project), debugging runtime/integration issues, verifying API behavior against real cluster services.

**Decision rule**: Skip telepresence for code-only tasks. Include it only when running the API or integration tests.

### Devin Usage

Devin runs on a Linux VM. Two approaches for telepresence:

- **Session-only**: Each session installs tools following `dev-env/AGENTS.md` and connects. Takes 2-3 extra minutes.
- **Machine setup (recommended)**: Pre-install tools via Devin Machine Configuration mode. Each session only needs `az login` + `set-dev-mac`.

For tasks that don't need telepresence (most code changes), skip the telepresence setup entirely to save time and ACUs.

### Running Tests

- **Unit tests**: `dotnet test code/test/Confirmit.CatiSupervisor.Api.xUnitTests/`
- **Integration tests** (requires telepresence): `dotnet test code/test/Confirmit.CatiSupervisor.Api.xIntegrationTests/`

**Running integration tests with telepresence**: Integration tests resolve the service URI via `GetServiceUri()` in the test fixture, which checks environment variables in order: `Confirmit__Development__Host` → `Confirmit__Deployment__Hostname` → fallback. When telepresence env vars are sourced from `~/.confirmit-env`, `Confirmit__Deployment__Hostname=localhost:5000` is already set, so tests automatically connect to the locally-running API on port 5000.

To run integration tests:
1. Start the API locally with telepresence (see [With Telepresence](#with-telepresence) above)
2. In a separate terminal, source the same env vars and run tests:
   ```bash
   source ~/.confirmit-env
   export Confirmit__Site__Config__RestApiURL="http://dictionary-api.horizons/"
   dotnet test code/test/Confirmit.CatiSupervisor.Api.xIntegrationTests/ --filter "FullyQualifiedName~HealthzTests"
   ```
3. Lightweight tests (HealthzTests, TimezonesTests) pass quickly. Heavier tests (ServiceTests) require full test data setup and may take longer.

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

1. `dotnet build code/Confirmit.CatiSupervisor.Api.sln` compiles without errors
2. `dotnet test code/test/Confirmit.CatiSupervisor.Api.xUnitTests/` passes
3. Integration tests pass (if telepresence is available)

## Notes

### Template-based Repository

This repository is built from the Confirmit MicroService template. Infrastructure files (Dockerfile, build.cake, Helm charts, OctopusDeploy configs) follow template conventions. Do not modify template files without a strong reason.

### Configuration Environments

- `appsettings.json` — Base configuration with Octopus placeholders
- `appsettings.Development.json` — Local development (no cluster access needed)
- `appsettings.TelepresenceDevelopment.json` — Telepresence development with cluster service URL overrides

Use `ASPNETCORE_ENVIRONMENT=TelepresenceDevelopment` when running with telepresence to load the correct service URL overrides (cluster DNS suffixes, legacy SOAP endpoints).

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

### RabbitMQ and Cache Invalidation

When modifying code that changes specific database tables (BvBackendInstance, BvDialers, BvBreakType, BvCallCenter, etc.), ensure a RabbitMQ message is published via `SqlTableUpdatedMessagePublisher` to clear in-memory cache in the backend. See the MR checklist for the full list of affected tables.
